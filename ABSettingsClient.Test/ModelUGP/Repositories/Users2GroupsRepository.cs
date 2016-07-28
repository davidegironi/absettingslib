using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;

namespace AB.Settings.Test.ModelUGP
{
    public class Users2GroupsRepository : GenericLinqDataRepository<ugp_users2group, ABUGPModel>
    {
        public Users2GroupsRepository() : base() { }
    }
}
