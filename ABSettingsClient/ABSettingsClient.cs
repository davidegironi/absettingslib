#region License
// Copyright (c) 2014 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace AB.Settings
{
    public class ABSettingsClient
    {
        /// <summary>
        /// private SqlConnection used by the instance
        /// </summary>
        private SqlConnection _sqlConnection = new SqlConnection();

        /// <summary>
        /// private userId initializated by constructor
        /// </summary>
        private readonly int _userId = -1;

        /// <summary>
        /// private logUsername initializated by constructor
        /// </summary>
        private readonly string _logUsername = "";

        /// <summary>
        /// private applicationId initializated by constructor
        /// </summary>
        private readonly int _applicationId = -1;

        /// <summary>
        /// Get userId for the current SettingsClient
        /// </summary>
        public int UserId
        {
            get
            {
                return _userId;
            }
        }

        /// <summary>
        /// Get logUsername for the current SettingsClient
        /// </summary>
        public string LogUsername
        {
            get
            {
                return _logUsername;
            }
        }

        /// <summary>
        /// Get applicationId for the current SettingsClient
        /// </summary>
        public int ApplicationId
        {
            get
            {
                return _applicationId;
            }
        }

        /// <summary>
        /// Class to collect all settings
        /// </summary>
        public SettingsSchema SettingsCollector { get; private set; }

        /// <summary>
        /// Settings Schema
        /// </summary>
        public class SettingsSchema
        {
            /// <summary>
            /// SettingsSchema collection
            /// </summary>
            private List<Setting> settings = new List<Setting>();

            /// <summary>
            /// Define a Setting by Application, Module and Setting names
            /// </summary>
            public class Setting
            {
                public string ApplicationName { get; private set; }
                public string ModuleName { get; private set; }
                public string SettingName { get; private set; }
                public string SettingDescription { get; private set; }
                public string SettingDefaultvalue { get; private set; }

                public Setting(string applicationName, string moduleName, string settingName, string settingDescription, string settingDefaultvalue)
                {
                    ApplicationName = applicationName;
                    ModuleName = moduleName;
                    SettingName = settingName;
                    SettingDescription = settingDescription;
                    SettingDefaultvalue = settingDefaultvalue;
                }

                public Setting(string applicationName, string moduleName, string settingName)
                    : this(applicationName, moduleName, settingName, null, null)
                { }
            }

            /// <summary>
            /// Add a Setting to SettingsSchema
            /// </summary>
            /// <param name="setting"></param>
            public void Add(Setting setting)
            {
                if (settings.Where(r => r.ApplicationName == setting.ApplicationName && r.ModuleName == setting.ModuleName && r.SettingName == setting.SettingName).Count() <= 0)
                    settings.Add(setting);
            }

            /// <summary>
            /// Get the SettingsSchema with all Setting listed
            /// </summary>
            /// <returns></returns>
            public IList<Setting> Get()
            {
                return settings.ToList();
            }
        }


        /// <summary>
        /// Build a SettingsClient
        /// </summary>
        public ABSettingsClient()
        {
            SettingsCollector = new SettingsSchema();
        }
        public ABSettingsClient(SqlConnection sqlConnection)
        {
            SettingsCollector = new SettingsSchema();
            _sqlConnection = sqlConnection;
        }
        public ABSettingsClient(SqlConnection sqlConnection, int userId, string logUsername)
        {
            SettingsCollector = new SettingsSchema();
            _sqlConnection = sqlConnection;
            _userId = userId;
            _logUsername = logUsername;
        }
        public ABSettingsClient(SqlConnection sqlConnection, int userId, string logUsername, int applicationId)
        {
            SettingsCollector = new SettingsSchema();
            _sqlConnection = sqlConnection;
            _userId = userId;
            _logUsername = logUsername;
            _applicationId = applicationId;
        }
        public ABSettingsClient(string sqlConnectionString)
        {
            SettingsCollector = new SettingsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
        }
        public ABSettingsClient(string sqlConnectionString, int userId, string logUsername)
        {
            SettingsCollector = new SettingsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
            _userId = userId;
            _logUsername = logUsername;
        }
        public ABSettingsClient(string sqlConnectionString, int userId, string logUsername, int applicationId)
        {
            SettingsCollector = new SettingsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
            _userId = userId;
            _logUsername = logUsername;
            _applicationId = applicationId;
        }
        public ABSettingsClient(string sqlConnectionString, int userId, string logUsername, string application)
        {
            SettingsCollector = new SettingsSchema();
            _sqlConnection.ConnectionString = sqlConnectionString;
            _userId = userId;
            _logUsername = logUsername;
            try
            {
                _applicationId = (int)GetApplicationId(_sqlConnection, application);
            }
            catch { }
        }


        /// <summary>
        /// Set a setting value the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="settingId"></param>
        /// <param name="value"></param>
        /// <param name="logUsername"></param>
        /// <returns></returns>
        public static int SetSettingValue(SqlConnection sqlConnection, int userId, int settingId, string value, string logUsername)
        {
            int ret = -1;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //check if settings already exists for this user
                int settingValueId = -1;
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT settingsvalues_id
FROM set_settingsvalues
WHERE
settings_id = @settings_id AND
users_id = @users_id";
                sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    settingValueId = sql_rd1.GetInt32(0);

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();
                }
                sql_rd1.Close();

                //update or insert the setting value
                if (settingValueId == -1)
                {
                    //insert the setting value
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    sql_cm1.CommandText = @"
INSERT INTO set_settingsvalues(
    settings_id,
    users_id,
    settingsvalues_value,
    settingsvalues_logusername)
VALUES(
    @settings_id,
    @users_id,
    @settingsvalues_value,
    @settingsvalues_logusername);
SELECT @@IDENTITY AS 'Identity';";
                    sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                    sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                    sql_cm1.Parameters.Add("@settingsvalues_value", SqlDbType.Text).Value = value;
                    sql_cm1.Parameters.Add("@settingsvalues_logusername", SqlDbType.VarChar, 256).Value = logUsername;
                    sql_rd1 = sql_rd1 = sql_cm1.ExecuteReader();
                    if (sql_rd1.Read())
                    {
                        ret = Convert.ToInt32(sql_rd1.GetDecimal(0));
                    }
                    sql_rd1.Close();
                }
                else
                { 
                    //update the setting value
                    sql_cm1 = new SqlCommand();
                    sql_cm1.Connection = sqlConnection;
                    sql_cm1.CommandType = CommandType.Text;
                    sql_cm1.CommandText = @"
UPDATE set_settingsvalues SET
    settingsvalues_value = @settingsvalues_value,
    settingsvalues_logusername = @settingsvalues_logusername
WHERE
    settingsvalues_id = @settingsvalues_id";
                    sql_cm1.Parameters.Add("@settingsvalues_value", SqlDbType.Text).Value = value;
                    sql_cm1.Parameters.Add("@settingsvalues_logusername", SqlDbType.VarChar, 256).Value = logUsername;
                    sql_cm1.Parameters.Add("@settingsvalues_id", SqlDbType.Int).Value = settingValueId;
                    sql_rd1 = sql_rd1 = sql_cm1.ExecuteReader();
                    ret = settingValueId;
                    sql_rd1.Close();
                }

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public int SetSettingValue(int userId, int settingId, string value, string logUsername)
        {
            return SetSettingValue(this._sqlConnection, userId, settingId, value, logUsername);
        }
        public int SetSettingValue(int settingId, string value)
        {
            return SetSettingValue(this._sqlConnection, this._userId, settingId, value, this._logUsername);
        }


        /// <summary>
        /// Remove a setting value the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="settingId"></param>
        /// <returns></returns>
        public static bool RemoveSettingValue(SqlConnection sqlConnection, int userId, int settingId)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //check if settings already exists for this user
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"DELETE FROM set_settingsvalues
WHERE
settings_id = @settings_id AND
users_id = @users_id";
                sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                if (sql_cm1.ExecuteNonQuery() > 0)
                {
                    ret = true;
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public bool RemoveSettingValue(int userId, int settingId)
        {
            return RemoveSettingValue(this._sqlConnection, userId, settingId);
        }
        public bool RemoveSettingValue(int settingId, string value)
        {
            return RemoveSettingValue(this._sqlConnection, this._userId, settingId);
        }


        /// <summary>
        /// Get a setting value the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="settingId"></param>
        /// <returns></returns>
        public static string GetSettingValue(SqlConnection sqlConnection, int userId, int settingId)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get setting by single user
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT settingsvalues_value
FROM set_settingsvalues
WHERE
settings_id = @settings_id AND
users_id = @users_id";
                sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                //get setting by all
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT settingsvalues_value
FROM set_settingsvalues
WHERE
settings_id = @settings_id AND
users_id IS NULL";
                sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public string GetSettingValue(int userId, int settingId)
        {
            return GetSettingValue(this._sqlConnection, userId, settingId);
        }
        public string GetSettingValue(int settingId)
        {
            return GetSettingValue(this._sqlConnection, this._userId, settingId);
        }


        /// <summary>
        /// Check if a setting value exists the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="settingId"></param>
        /// <returns></returns>
        public static bool HasSettingValue(SqlConnection sqlConnection, int userId, int settingId)
        {
            bool ret = false;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get setting by single user
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT settingsvalues_id
FROM set_settingsvalues
WHERE
settings_id = @settings_id AND
users_id = @users_id";
                sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                sql_cm1.Parameters.Add("@users_id", SqlDbType.Int).Value = userId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = true;

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                //get setting by all
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT settingsvalues_id
FROM set_settingsvalues
WHERE
settings_id = @settings_id AND
users_id IS NULL";
                sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = true;

                    sql_rd1.Close();

                    sql_rd1.Dispose();
                    sql_cm1.Dispose();

                    return ret;
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public bool HasSettingValue(int userId, int settingId)
        {
            return HasSettingValue(this._sqlConnection, userId, settingId);
        }
        public bool HasSettingValue(int settingId)
        {
            return HasSettingValue(this._sqlConnection, this._userId, settingId);
        }


        /// <summary>
        /// Get all Settings for the selected User
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="userId"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static IDictionary<string, string> GetUserSettings(SqlConnection sqlConnection, int userId, int moduleId)
        {
            Dictionary<string, string> ret = new Dictionary<string, string>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                //get all settings for this module
                List<int> settingsIdList = GetSettingsId(sqlConnection, moduleId).ToList();

                //add single settings value
                foreach (int settingId in settingsIdList)
                {
                    if (HasSettingValue(sqlConnection, userId, settingId))
                    {
                        string settingValue = GetSettingValue(sqlConnection, userId, settingId);
                        string settingName = GetSettingName(sqlConnection, settingId);
                        if (ret.Where(r => r.Key == settingName).Count() <= 0)
                            ret.Add(settingName, settingValue);
                    }
                }
            }
            catch { }

            return ret;
        }
        public IDictionary<string, string> GetUserSettings(int userId, int moduleId)
        {
            return GetUserSettings(this._sqlConnection, userId, moduleId);
        }
        public IDictionary<string, string> GetUserSettings(int moduleId)
        {
            return GetUserSettings(this._sqlConnection, this._userId, moduleId);
        }


        /// <summary>
        /// Get an Application name by id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="applicationId"></param>
        /// <returns></returns>
        public static string GetApplicationName(SqlConnection sqlConnection, int applicationId)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get settings_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT applications_name FROM set_applications WHERE applications_id = @applications_id";
                sql_cm1.Parameters.Add("@applications_id", SqlDbType.Int).Value = applicationId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public string GetApplicationName(int applicationId)
        {
            return GetApplicationName(this._sqlConnection, applicationId);
        }


        /// <summary>
        /// Get a Module name by id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static string GetModuleName(SqlConnection sqlConnection, int moduleId)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get settings_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT modules_name FROM set_modules WHERE modules_id = @modules_id";
                sql_cm1.Parameters.Add("@modules_id", SqlDbType.Int).Value = moduleId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public string GetModuleName(int moduleId)
        {
            return GetModuleName(this._sqlConnection, moduleId);
        }


        /// <summary>
        /// Get a Setting name by Id
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="settingId"></param>
        /// <returns></returns>
        public static string GetSettingName(SqlConnection sqlConnection, int settingId)
        {
            string ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get settings_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT settings_name FROM set_settings WHERE settings_id = @settings_id";
                sql_cm1.Parameters.Add("@settings_id", SqlDbType.Int).Value = settingId;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetString(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public string GetSettingName(int settingId)
        {
            return GetSettingName(this._sqlConnection, settingId);
        }


        /// <summary>
        /// Get an Application id by name
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="application"></param>
        /// <param name="applicationIdNull"></param>
        /// <returns></returns>
        public static Nullable<int> GetApplicationId(SqlConnection sqlConnection, string application)
        {
            Nullable<int> ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get settings_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT applications_id FROM set_applications WHERE applications_name = @applications_name";
                sql_cm1.Parameters.Add("@applications_name", SqlDbType.VarChar, 128).Value = application;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetInt32(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public Nullable<int> GetApplicationId(string application)
        {
            return GetApplicationId(this._sqlConnection, application);
        }


        /// <summary>
        /// Get a Module id by name
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="applicationId"></param>
        /// <param name="module"></param>
        /// <param name="moduleIdNull"></param>
        /// <returns></returns>
        public static Nullable<int> GetModuleId(SqlConnection sqlConnection, int applicationId, string module)
        {
            Nullable<int> ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get settings_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT modules_id FROM set_modules WHERE applications_id = @applications_id AND modules_name = @modules_name";
                sql_cm1.Parameters.Add("@applications_id", SqlDbType.Int).Value = applicationId;
                sql_cm1.Parameters.Add("@modules_name", SqlDbType.VarChar, 128).Value = module;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetInt32(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public Nullable<int> GetModuleId(int applicationId, string module)
        {
            return GetModuleId(this._sqlConnection, applicationId, module);
        }


        /// <summary>
        /// Get a Setting id by name
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="moduleId"></param>
        /// <param name="setting"></param>
        /// <param name="settingIdNull"></param>
        /// <returns></returns>
        public static Nullable<int> GetSettingId(SqlConnection sqlConnection, int moduleId, string setting)
        {
            Nullable<int> ret = null;

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get settings_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT set_settings.settings_id
FROM set_modules INNER JOIN
set_settings ON set_modules.modules_id = set_settings.modules_id
WHERE
(set_settings.settings_name = @settings_name) AND
(set_modules.modules_id = @modules_id)";
                sql_cm1.Parameters.Add("@modules_id", SqlDbType.Int).Value = moduleId;
                sql_cm1.Parameters.Add("@settings_name", SqlDbType.VarChar, 128).Value = setting;
                sql_rd1 = sql_cm1.ExecuteReader();
                if (sql_rd1.Read())
                {
                    ret = sql_rd1.GetInt32(0);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public Nullable<int> GetSettingId(int moduleId, string setting)
        {
            return GetSettingId(this._sqlConnection, moduleId, setting);
        }


        /// <summary>
        /// Get all Applications
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        public static IList<int> GetApplicationsId(SqlConnection sqlConnection)
        {
            List<int> ret = new List<int>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get applications_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT applications_id, applications_name FROM set_applications ORDER BY applications_name";
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int applications_id = sql_rd1.GetInt32(0);
                    if (!ret.Contains(applications_id))
                        ret.Add(applications_id);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<int> GetApplicationsId()
        {
            return GetApplicationsId(this._sqlConnection);
        }


        /// <summary>
        /// Get all Modules for the selected Application
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="applicationId"></param>
        /// <returns></returns>
        public static IList<int> GetModulesId(SqlConnection sqlConnection, int applicationId)
        {
            List<int> ret = new List<int>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                //get applications_id
                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT modules_id, modules_name FROM set_modules WHERE applications_id = @applications_id ORDER BY modules_name";
                sql_cm1.Parameters.Add("@applications_id", SqlDbType.Int).Value = applicationId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int modules_id = sql_rd1.GetInt32(0);
                    if (!ret.Contains(modules_id))
                        ret.Add(modules_id);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<int> GetModulesId(int applicationId)
        {
            return GetModulesId(this._sqlConnection, applicationId);
        }


        /// <summary>
        /// Get all Settings for a Module
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="moduleId"></param>
        /// <returns></returns>
        public static IList<int> GetSettingsId(SqlConnection sqlConnection, int moduleId)
        {
            List<int> ret = new List<int>();

            if (!OpenSQLConnection(sqlConnection))
                return ret;

            try
            {
                SqlCommand sql_cm1 = null;
                SqlDataReader sql_rd1 = null;

                sql_cm1 = new SqlCommand();
                sql_cm1.Connection = sqlConnection;
                sql_cm1.CommandType = CommandType.Text;
                sql_cm1.CommandText = @"SELECT settings_id, settings_name FROM set_settings WHERE modules_id = @modules_id ORDER BY settings_name";
                sql_cm1.Parameters.Add("@modules_id", SqlDbType.Int).Value = moduleId;
                sql_rd1 = sql_cm1.ExecuteReader();
                while (sql_rd1.Read())
                {
                    int settings_id = sql_rd1.GetInt32(0);
                    if (!ret.Contains(settings_id))
                        ret.Add(settings_id);
                }
                sql_rd1.Close();

                sql_rd1.Dispose();
                sql_cm1.Dispose();
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public IList<int> GetSettingsId(int moduleId)
        {
            return GetSettingsId(this._sqlConnection, moduleId);
        }


        /// <summary>
        /// Open an SqlConnection
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <returns></returns>
        private static bool OpenSQLConnection(SqlConnection sqlConnection)
        {
            bool ret = false;

            try
            {
                if (sqlConnection != null)
                {
                    if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                        sqlConnection.Open();

                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        return true;
                    }
                }
            }
            catch { }

            return ret;
        }
    }
}
