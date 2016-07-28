using AB.LinqData.Model;
using AB.Settings.Test.ModelSET;
using AB.Settings.Test.ModelSET.Entity;

namespace AB.Settings.Test.ModelSET
{
    public class ModulesRepository : GenericLinqDataRepository<set_module, ABSETModel>
    {
        public ModulesRepository() : base() { }
    }
}
