using AB.LinqData.Model;
using AB.Settings.Test.ModelUGP.Entity;
using System;

namespace AB.Settings.Test.ModelUGP
{
    public class ABUGPModel : GenericLinqDataModel
    {
        // Repositories
        public ApplicationsRepository Applications { get; protected set; }
        public Groups2GroupsRepository Groups2Groups { get; protected set; }
        public GroupsRepository Groups { get; protected set; }
        public ModulesRepository Modules { get; protected set; }
        public PermissionsMembersRepository PermissionsMembers { get; protected set; }
        public PermissionsRepository Permissions { get; protected set; }
        public Users2GroupsRepository Users2Groups { get; protected set; }
        public UsersExtraAttributesRepository UsersExtraAttributes { get; protected set; }
        public UsersRepository Users { get; protected set; }

        /// <summary>
        /// Initialize the model
        /// </summary>
        /// <param name="connectionString"></param>
        public ABUGPModel(string connectionString)
        {
            Type contextType = typeof(DataClasses_ugpDataContext);
            object[] contextParameters = new object[] { connectionString };

            Initialize(contextType, contextParameters);
        }
    }
}