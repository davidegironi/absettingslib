using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;

namespace AB.Settings.Test.ModelUGP
{
    public class ApplicationsRepository : GenericLinqDataRepository<ugp_application, ABUGPModel>
    {
        public ApplicationsRepository() : base() { }
    }
}
