using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;

namespace AB.Settings.Test.ModelUGP
{
    public class UsersExtraAttributesRepository : GenericLinqDataRepository<ugp_usersextraattribute, ABUGPModel>
    {
        public UsersExtraAttributesRepository() : base() { }
    }
}
