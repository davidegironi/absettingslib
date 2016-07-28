using AB.LinqData.Model;
using AB.Settings.Test.ModelSET;
using AB.Settings.Test.ModelSET.Entity;

namespace AB.Settings.Test.ModelSET
{
    public class SettingsValuesRepository : GenericLinqDataRepository<set_settingsvalue, ABSETModel>
    {
        public SettingsValuesRepository() : base() { }
    }
}
