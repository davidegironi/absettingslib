using AB.LinqData.Model;
using AB.Settings.Test.ModelSET.Entity;
using System;

namespace AB.Settings.Test.ModelSET
{
    public class ABSETModel : GenericLinqDataModel
    {
        // Repositories
        public ApplicationsRepository Applications { get; protected set; }
        public ModulesRepository Modules { get; protected set; }
        public SettingsRepository Settings { get; protected set; }
        public SettingsValuesRepository SettingsValues { get; protected set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="connectionString"></param>
        public ABSETModel(string connectionString)
        {
            Type contextType = typeof(DataClasses_setDataContext);
            object[] contextParameters = new object[] { connectionString };

            Initialize(contextType, contextParameters);
        }
    }
}