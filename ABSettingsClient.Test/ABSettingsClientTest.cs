using AB.Settings.Test.ModelSET;
using AB.Settings.Test.ModelSET.Entity;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace AB.Settings.Test
{
    [TestFixture]
    public partial class ABSettingsClientTest
    {
        ABUGPModel ugpmodel;
        ABSETModel setmodel;
        ABSettingsClient settingsclient;

        public ABSettingsClientTest()
        {
            ugpmodel = new ABUGPModel(ConfigurationManager.AppSettings["ugpConnectionString"]);
            setmodel = new ABSETModel(ConfigurationManager.AppSettings["setConnectionString"]);
            settingsclient = new ABSettingsClient(ConfigurationManager.AppSettings["settingsConnectionString"]);

            //add users
            try
            {
                ugpmodel.Users.Add(new ugp_user() { users_username = "Test_User4", users_displayname = "Test User4" });
            }
            catch { }
            try
            {
                ugpmodel.Users.Add(new ugp_user() { users_username = "Test_User5", users_displayname = "Test User5" });
            }
            catch { }

            //remove settings
            setmodel.Settings.Remove(setmodel.Settings.List(r => r.settings_name == "Test_A4M2Set2").ToArray());
            setmodel.Settings.Remove(setmodel.Settings.List(r => r.settings_name == "Test_A4M2Set1").ToArray());
            setmodel.Modules.Remove(setmodel.Modules.List(r => r.modules_name == "Test_A4Module2").ToArray());
            setmodel.Settings.Remove(setmodel.Settings.List(r => r.settings_name == "Test_A4M1Set3").ToArray());
            setmodel.Settings.Remove(setmodel.Settings.List(r => r.settings_name == "Test_A4M1Set2").ToArray());
            setmodel.Settings.Remove(setmodel.Settings.List(r => r.settings_name == "Test_A4M1Set1").ToArray());
            setmodel.Modules.Remove(setmodel.Modules.List(r => r.modules_name == "Test_A4Module1").ToArray());
            setmodel.Applications.Remove(setmodel.Applications.List(r => r.applications_name == "Test_App4").ToArray());

            //add settings
            int applications_id = -1;
            int modules_id = -1;
            setmodel.Applications.Add(new set_application()
            {
                applications_name = "Test_App4"
            });
            applications_id = applications_id = setmodel.Applications.FirstOrDefault(r => r.applications_name == "Test_App4").applications_id;
            setmodel.Modules.Add(new set_module()
            {
                applications_id = applications_id,
                modules_name = "Test_A4Module1"
            });
            modules_id = setmodel.Modules.FirstOrDefault(r => r.applications_id == applications_id && r.modules_name == "Test_A4Module1").modules_id;
            setmodel.Settings.Add(new set_setting()
            {
                modules_id = modules_id,
                settings_name = "Test_A4M1Set1"
            });
            setmodel.Settings.Add(new set_setting()
            {
                modules_id = modules_id,
                settings_name = "Test_A4M1Set2"
            });
            setmodel.Settings.Add(new set_setting
                ()
            {
                modules_id = modules_id,
                settings_name = "Test_A4M1Set3"
            });
            setmodel.Modules.Add(new set_module()
            {
                applications_id = applications_id,
                modules_name = "Test_A4Module2"
            });
            modules_id = setmodel.Modules.FirstOrDefault(r => r.applications_id == applications_id && r.modules_name == "Test_A4Module2").modules_id;
            setmodel.Settings.Add(new set_setting()
            {
                modules_id = modules_id,
                settings_name = "Test_A4M2Set1"
            });
            setmodel.Settings.Add(new set_setting()
            {
                modules_id = modules_id,
                settings_name = "Test_A4M2Set2"
            });
        }

        [Test]
        public void GetApplicationsId1()
        {
            Assert.That(settingsclient.GetApplicationsId().Count, Is.GreaterThan(0));
        }

        [Test]
        public void GetModulesId1()
        {
            int applicationId = (int)settingsclient.GetApplicationId("Test_App4");
            Assert.That(settingsclient.GetModulesId(applicationId).Count, Is.EqualTo(2));
        }

        [Test]
        public void GetSettingsId1()
        {
            int applicationId = (int)settingsclient.GetApplicationId("Test_App4");
            int moduleId = (int)settingsclient.GetModuleId(applicationId, "Test_A4Module1");
            Assert.That(settingsclient.GetSettingsId(moduleId).Count, Is.EqualTo(3));
        }

        [Test]
        public void GetApplicationId1()
        {
            Assert.That(settingsclient.GetApplicationId("Test_App4"), Is.Not.EqualTo(null));
        }

        [Test]
        public void GetModuleId1()
        {
            int applicationId = (int)settingsclient.GetApplicationId("Test_App4");
            Assert.That(settingsclient.GetModuleId(applicationId, "Test_A4Module1"), Is.Not.EqualTo(null));
        }

        [Test]
        public void GetSettingId1()
        {
            int applicationId = (int)settingsclient.GetApplicationId("Test_App4");
            int moduleId = (int)settingsclient.GetModuleId(applicationId, "Test_A4Module1");
            Assert.That(settingsclient.GetSettingId(moduleId, "Test_A4M1Set1"), Is.Not.EqualTo(null));
        }

        [Test]
        public void GetApplicationName1()
        {
            Assert.That(settingsclient.GetApplicationName((int)settingsclient.GetApplicationId("Test_App4")), Is.EqualTo("Test_App4"));
        }

        [Test]
        public void GetModuleName1()
        {
            int applicationId = (int)settingsclient.GetApplicationId("Test_App4");
            Assert.That(settingsclient.GetModuleName((int)settingsclient.GetModuleId(applicationId, "Test_A4Module1")), Is.EqualTo("Test_A4Module1"));
        }

        [Test]
        public void GetSettingName1()
        {
            int applicationId = (int)settingsclient.GetApplicationId("Test_App4");
            int moduleId = (int)settingsclient.GetModuleId(applicationId, "Test_A4Module1");
            Assert.That(settingsclient.GetSettingName((int)settingsclient.GetSettingId(moduleId, "Test_A4M1Set1")), Is.EqualTo("Test_A4M1Set1"));
        }


        [Test]
        public void HasSettingValue1()
        {
            int settings_id = setmodel.Settings.FirstOrDefault(r => r.settings_name == "Test_A4M1Set1").settings_id;
            int users_id1 = ugpmodel.Users.FirstOrDefault(r => r.users_username == "Test_User4").users_id;

            setmodel.SettingsValues.Remove(setmodel.SettingsValues.List(r => r.settings_id == settings_id).ToArray());

            set_settingsvalue settingsvalues1 = new set_settingsvalue()
            {
                settings_id = settings_id,
                users_id = null,
                settingsvalues_value = "a"
            };

            Assert.IsFalse(settingsclient.HasSettingValue(users_id1, settings_id));
            setmodel.SettingsValues.Add(settingsvalues1);
            Assert.IsTrue(settingsclient.HasSettingValue(users_id1, settings_id));

            setmodel.SettingsValues.Remove(settingsvalues1);
        }

        [Test]
        public void GetSettingValue1()
        {
            int settings_id = setmodel.Settings.FirstOrDefault(r => r.settings_name == "Test_A4M1Set1").settings_id;
            int users_id1 = ugpmodel.Users.FirstOrDefault(r => r.users_username == "Test_User4").users_id;

            setmodel.SettingsValues.Remove(setmodel.SettingsValues.List(r => r.settings_id == settings_id).ToArray());

            set_settingsvalue settingsvalues1 = new set_settingsvalue()
            {
                settings_id = settings_id,
                users_id = null,
                settingsvalues_value = "a"
            };
            set_settingsvalue settingsvalues2 = new set_settingsvalue()
            {
                settings_id = settings_id,
                users_id = users_id1,
                settingsvalues_value = "u"
            };

            setmodel.SettingsValues.Add(settingsvalues1);
            Assert.That(settingsclient.GetSettingValue(users_id1, settings_id), Is.EqualTo("a"));

            setmodel.SettingsValues.Add(settingsvalues2);
            Assert.That(settingsclient.GetSettingValue(users_id1, settings_id), Is.EqualTo("u"));

            setmodel.SettingsValues.Remove(settingsvalues1);
            setmodel.SettingsValues.Remove(settingsvalues2);
        }

        [Test]
        public void SetSettingValue1()
        {
            int settings_id = setmodel.Settings.FirstOrDefault(r => r.settings_name == "Test_A4M1Set1").settings_id;
            int users_id1 = ugpmodel.Users.FirstOrDefault(r => r.users_username == "Test_User4").users_id;

            setmodel.SettingsValues.Remove(setmodel.SettingsValues.List(r => r.settings_id == settings_id).ToArray());

            Assert.That(settingsclient.SetSettingValue(users_id1, settings_id, "u1", "test"), Is.Not.EqualTo(-1));
            Assert.That(settingsclient.GetSettingValue(users_id1, settings_id), Is.EqualTo("u1"));
            Assert.That(settingsclient.SetSettingValue(users_id1, settings_id, "uq", "test"), Is.Not.EqualTo(-1));
            Assert.That(settingsclient.GetSettingValue(users_id1, settings_id), Is.EqualTo("uq"));

            setmodel.SettingsValues.Remove(setmodel.SettingsValues.List(r => r.settings_id == settings_id).ToArray());
        }

        [Test]
        public void RemoveSettingValue1()
        {
            int settings_id1 = setmodel.Settings.FirstOrDefault(r => r.settings_name == "Test_A4M1Set1").settings_id;
            int users_id1 = ugpmodel.Users.FirstOrDefault(r => r.users_username == "Test_User4").users_id;

            setmodel.SettingsValues.Remove(setmodel.SettingsValues.List(r => r.settings_id == settings_id1).ToArray());

            set_settingsvalue settingsvalues1 = new set_settingsvalue()
            {
                settings_id = settings_id1,
                users_id = users_id1,
                settingsvalues_value = "u1"
            };
            set_settingsvalue settingsvalues2 = new set_settingsvalue()
            {
                settings_id = settings_id1,
                users_id = null,
                settingsvalues_value = "a1"
            };

            setmodel.SettingsValues.Add(settingsvalues2);
            Assert.IsFalse(settingsclient.RemoveSettingValue(users_id1, settings_id1));
            setmodel.SettingsValues.Add(settingsvalues1);
            Assert.IsTrue(settingsclient.RemoveSettingValue(users_id1, settings_id1));

            setmodel.SettingsValues.Remove(settingsvalues2);
        }

        [Test]
        public void GetUserSettings1()
        {
            int modules_id1 = setmodel.Settings.FirstOrDefault(r => r.settings_name == "Test_A4M1Set1").modules_id;
            int settings_id1 = setmodel.Settings.FirstOrDefault(r => r.settings_name == "Test_A4M1Set1").settings_id;
            int settings_id2 = setmodel.Settings.FirstOrDefault(r => r.settings_name == "Test_A4M1Set2").settings_id;
            int users_id1 = ugpmodel.Users.FirstOrDefault(r => r.users_username == "Test_User4").users_id;
            int users_id2 = ugpmodel.Users.FirstOrDefault(r => r.users_username == "Test_User5").users_id;

            setmodel.SettingsValues.Remove(setmodel.SettingsValues.List(r => r.settings_id == settings_id1).ToArray());
            setmodel.SettingsValues.Remove(setmodel.SettingsValues.List(r => r.settings_id == settings_id2).ToArray());

            set_settingsvalue settingsvalues1 = new set_settingsvalue()
            {
                settings_id = settings_id1,
                users_id = users_id1,
                settingsvalues_value = "u1"
            };
            set_settingsvalue settingsvalues2 = new set_settingsvalue()
            {
                settings_id = settings_id1,
                users_id = null,
                settingsvalues_value = "a1"
            };
            set_settingsvalue settingsvalues3 = new set_settingsvalue()
            {
                settings_id = settings_id1,
                users_id = users_id2,
                settingsvalues_value = "u1"
            };

            setmodel.SettingsValues.Add(settingsvalues1);
            setmodel.SettingsValues.Add(settingsvalues2);
            setmodel.SettingsValues.Add(settingsvalues3);
            Assert.That(settingsclient.GetUserSettings(users_id1, modules_id1).Where(r => r.Key == "Test_A4M1Set1").Count(), Is.AtMost(1));
            Assert.That(settingsclient.GetUserSettings(users_id1, modules_id1).Where(r => r.Key == "Test_A4M1Set2").Count(), Is.AtMost(1));
            Assert.That(settingsclient.GetUserSettings(users_id2, modules_id1).Where(r => r.Key == "Test_A4M1Set2").Count(), Is.EqualTo(0));

            setmodel.SettingsValues.Remove(settingsvalues1);
            setmodel.SettingsValues.Remove(settingsvalues2);
            setmodel.SettingsValues.Remove(settingsvalues3);
        }

        [Test]
        public void SettingsSchemaTest()
        {
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module1", "Setting1"));
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module1", "Setting1"));
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module1", "Setting2"));
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module1", "Setting3"));
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module2", "Setting1"));
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App1", "Module2", "Setting2"));
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App2", "Module1", "Setting1"));
            settingsclient.SettingsCollector.Add(new ABSettingsClient.SettingsSchema.Setting("App2", "Module1", "Setting2"));

            List<ABSettingsClient.SettingsSchema.Setting> settings = settingsclient.SettingsCollector.Get().ToList();

            Assert.That(settings.Count, Is.EqualTo(7));

            Console.WriteLine();
            foreach (var groupApplication in settings.GroupBy(p => p.ApplicationName))
            {
                string applicationName = groupApplication.Key;
                Console.WriteLine(applicationName);
                foreach (var groupModule in groupApplication.GroupBy(p => p.ModuleName))
                {
                    string moduleName = groupModule.Key;
                    Console.WriteLine("  " + moduleName);
                    foreach (var setting in groupModule)
                    {
                        string settingName = setting.SettingName;
                        Console.WriteLine("  " + "  " + settingName);
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
