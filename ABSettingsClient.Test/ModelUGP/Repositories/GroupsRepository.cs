using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;

namespace AB.Settings.Test.ModelUGP
{
    public class GroupsRepository : GenericLinqDataRepository<ugp_group, ABUGPModel>
    {
        public GroupsRepository() : base() { }
    }
}
