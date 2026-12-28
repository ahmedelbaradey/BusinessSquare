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
    }

    public static class Tenants
    {
        public const string View = "Tenants.View";
        public const string Manage = "Tenants.Manage";
    }

    public static readonly IReadOnlyList<string> All =
    [
        Dashboard.View,
        Organizations.View, Organizations.Manage,
        Properties.View, Properties.Create, Properties.Edit, Properties.Delete,
        Units.View, Units.Create, Units.Edit, Units.Delete, Units.Publish,
        Owners.View, Owners.Manage,
        Agreements.View, Agreements.Manage,
        Tenants.View, Tenants.Manage
    ];
}
