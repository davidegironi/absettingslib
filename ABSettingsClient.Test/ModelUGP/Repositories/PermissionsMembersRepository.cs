using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP;
using AB.Settings.Test.ModelUGP.Entity;

namespace AB.Settings.Test.ModelUGP
{
    public class PermissionsMembersRepository : GenericLinqDataRepository<ugp_permissionsmember, ABUGPModel>
    {
        public PermissionsMembersRepository() : base() { }
    }
}
