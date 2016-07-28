using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;

namespace AB.Settings.Test.ModelUGP
{
    public class ModulesRepository : GenericLinqDataRepository<ugp_module, ABUGPModel>
    {
        public ModulesRepository() : base() { }
    }
}
