using System;
using System.Collections.Generic;
using System.Text;

namespace Nexus.Domain.Constants;

public static class Permissions
{
    public const string ClaimType = "permission";

    public static class Cart
    {
        public const string Read = "Permissions.Cart.Read";
        public const string Manage = "Permissions.Cart.Manage";
    }

    public static class Catalog
    {
        public const string Read = "Permissions.Catalog.Read";
        public const string Create = "Permissions.Catalog.Create";
        public const string Update = "Permissions.Catalog.Update";
        public const string Delete = "Permissions.Catalog.Delete";
    }

    public static class Identity
    {
        public const string Read = "Permissions.Identity.Read";
        public const string ManageUsers = "Permissions.Identity.ManageUsers";
        public const string ManageRoles = "Permissions.Identity.ManageRoles";
    }

    public static class Inventory
    {
        public const string Read = "Permissions.Inventory.Read";
        public const string Adjust = "Permissions.Inventory.Adjust";
        public const string Reserve = "Permissions.Inventory.Reserve";
        public const string ManageWarehouses = "Permissions.Inventory.ManageWarehouses";
    }

    public static class Loyalty
    {
        public const string Read = "Permissions.Loyalty.Read";
        public const string Manage = "Permissions.Loyalty.Manage";
        public const string Redeem = "Permissions.Loyalty.Redeem";
    }

    public static class Ordering
    {
        public const string Read = "Permissions.Ordering.Read";
        public const string ReadAll = "Permissions.Ordering.ReadAll";
        public const string Create = "Permissions.Ordering.Create";
        public const string Cancel = "Permissions.Ordering.Cancel";
        public const string Complete = "Permissions.Ordering.Complete";
    }

    public static class Payments
    {
        public const string Read = "Permissions.Payments.Read";
        public const string Initiate = "Permissions.Payments.Initiate";
        public const string Refund = "Permissions.Payments.Refund";
    }

    public static class Promotions
    {
        public const string Read = "Permissions.Promotions.Read";
        public const string Manage = "Permissions.Promotions.Manage";
    }

    public static class Returns
    {
        public const string Read = "Permissions.Returns.Read";
        public const string Request = "Permissions.Returns.Request";
        public const string Review = "Permissions.Returns.Review";
    }

    public static class Reviews
    {
        public const string Read = "Permissions.Reviews.Read";
        public const string Submit = "Permissions.Reviews.Submit";
        public const string Moderate = "Permissions.Reviews.Moderate";
    }

    public static class Shipping
    {
        public const string Read = "Permissions.Shipping.Read";
        public const string Dispatch = "Permissions.Shipping.Dispatch";
        public const string UpdateTracking = "Permissions.Shipping.UpdateTracking";
    }

    public static IReadOnlyList<string> All { get; } =
    [
        Cart.Read, Cart.Manage,
        Catalog.Read, Catalog.Create, Catalog.Update, Catalog.Delete,
        Identity.Read, Identity.ManageUsers, Identity.ManageRoles,
        Inventory.Read, Inventory.Adjust, Inventory.Reserve, Inventory.ManageWarehouses,
        Loyalty.Read, Loyalty.Manage, Loyalty.Redeem,
        Ordering.Read, Ordering.ReadAll, Ordering.Create, Ordering.Cancel, Ordering.Complete,
        Payments.Read, Payments.Initiate, Payments.Refund,
        Promotions.Read, Promotions.Manage,
        Returns.Read, Returns.Request, Returns.Review,
        Reviews.Read, Reviews.Submit, Reviews.Moderate,
        Shipping.Read, Shipping.Dispatch, Shipping.UpdateTracking
    ];
}
