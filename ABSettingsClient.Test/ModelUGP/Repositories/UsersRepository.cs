using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;

namespace AB.Settings.Test.ModelUGP
{
    public class UsersRepository : GenericLinqDataRepository<ugp_user, ABUGPModel>
    {
        public UsersRepository() : base() { }
    }
}
