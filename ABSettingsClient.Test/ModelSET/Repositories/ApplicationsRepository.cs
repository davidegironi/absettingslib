using AB.LinqData.Model;
using AB.Settings.Test.ModelSET;
using AB.Settings.Test.ModelSET.Entity;

namespace AB.Settings.Test.ModelSET
{
    public class ApplicationsRepository : GenericLinqDataRepository<set_application, ABSETModel>
    {
        public ApplicationsRepository() : base() { }
    }
}
