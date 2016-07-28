using AB.LinqData.Model;
using AB.Settings.Test.ModelSET;
using AB.Settings.Test.ModelSET.Entity;

namespace AB.Settings.Test.ModelSET
{
    public class SettingsRepository : GenericLinqDataRepository<set_setting, ABSETModel>
    {
        public SettingsRepository() : base() { }
    }
}
