namespace BusinessSquare.Shared.Contracts;

/// <summary>The permission catalogue ("Module.Action"). Each one is also an authorization policy of the same name.</summary>
public static class Permissions
{
    public static class Dashboard { public const string View = "Dashboard.View"; }

    public static class Organizations
    {
        public const string View = "Organizations.View";
        public const string Manage = "Organizations.Manage";
    }

    public static class Properties
    {
        public const string View = "Properties.View";
        public const string Create = "Properties.Create";
        public const string Edit = "Properties.Edit";
        public const string Delete = "Properties.Delete";
    }

    public static class Units
    {
        public const string View = "Units.View";
        public const string Create = "Units.Create";
        public const string Edit = "Units.Edit";
        public const string Delete = "Units.Delete";
        public const string Publish = "Units.Publish";
        /// <summary>Ready, under maintenance or awaiting inspection.</summary>
        public const string ChangeCondition = "Units.ChangeCondition";
        /// <summary>Open, blocked or off the market, and for now also who has the unit, until offers and contracts record that.</summary>
        public const string ChangeAvailability = "Units.ChangeAvailability";
    }

    public static class Owners
    {
        public const string View = "Owners.View";
        public const string Manage = "Owners.Manage";
    }

    public static class Agreements
    {
        public const string View = "Agreements.View";
        public const string Manage = "Agreements.Manage";
        public const string Approve = "Agreements.Approve";
    }

    public static class Tenants
    {
        public const string View = "Tenants.View";
        public const string Manage = "Tenants.Manage";
    }

    /// <summary>Requests from visitors.</summary>
    public static class Leads
    {
        public const string View = "Leads.View";
        /// <summary>Assign requests to employees and settle what the CRM could not.</summary>
        public const string Manage = "Leads.Manage";
        /// <summary>Work on the requests assigned to oneself, and see no others.</summary>
        public const string ViewOwn = "Leads.ViewOwn";
    }

    public static class Viewings
    {
        public const string View = "Viewings.View";
        /// <summary>Plan, move and cancel viewings and record what came of them.</summary>
        public const string Manage = "Viewings.Manage";
        /// <summary>The same for the viewings one does oneself and those of one's own requests, and no others.</summary>
        public const string ManageOwn = "Viewings.ManageOwn";
    }

    /// <summary>People of a tenant who may use the Tenant Portal.</summary>
    public static class PortalUsers
    {
        public const string View = "PortalUsers.View";
        public const string Manage = "PortalUsers.Manage";
    }

    /// <summary>Employees and their roles. Only super admins change them.</summary>
    public static class Users { public const string View = "Users.View"; }

    public static readonly IReadOnlyList<string> All =
    [
        Dashboard.View,
        Organizations.View, Organizations.Manage,
        Properties.View, Properties.Create, Properties.Edit, Properties.Delete,
        Units.View, Units.Create, Units.Edit, Units.Delete, Units.Publish, Units.ChangeCondition, Units.ChangeAvailability,
        Owners.View, Owners.Manage,
        Agreements.View, Agreements.Manage, Agreements.Approve,
        Tenants.View, Tenants.Manage,
        Leads.View, Leads.Manage, Leads.ViewOwn,
        Viewings.View, Viewings.Manage, Viewings.ManageOwn,
        PortalUsers.View, PortalUsers.Manage,
        Users.View
    ];

    /// <summary>What super admins may do, in every organization. They look after the system, not the customers and their contracts.</summary>
    public static readonly IReadOnlyList<string> OfSuperAdmin =
    [
        .. All.Except([Owners.Manage, Agreements.Manage, Agreements.Approve, Tenants.Manage, Leads.Manage, Leads.ViewOwn, Viewings.Manage, Viewings.ManageOwn])
    ];
}
