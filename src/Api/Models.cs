using System.Text.Json.Serialization;

namespace Ecoparcel.Sdk;

/// <summary>Extras an order can carry.</summary>
public static class AddOn
{
    /// <summary><c>additional_protection</c></summary>
    public const string AdditionalProtection = "additional_protection";

    /// <summary><c>flexible_cancellation</c></summary>
    public const string FlexibleCancellation = "flexible_cancellation";
}

/// <summary><c>waiting_for_courier</c>: the courier has not confirmed yet, so nothing is refunded yet.</summary>
public static class CancellationState
{
    /// <summary><c>done</c></summary>
    public const string Done = "done";

    /// <summary><c>waiting_for_courier</c></summary>
    public const string WaitingForCourier = "waiting_for_courier";
}

/// <summary>Reason for export.</summary>
public static class ContentsType
{
    /// <summary><c>sale_of_goods</c></summary>
    public const string SaleOfGoods = "sale_of_goods";

    /// <summary><c>gift</c></summary>
    public const string Gift = "gift";

    /// <summary><c>commercial_sample</c></summary>
    public const string CommercialSample = "commercial_sample";

    /// <summary><c>returned_goods</c></summary>
    public const string ReturnedGoods = "returned_goods";

    /// <summary><c>personal_effects</c></summary>
    public const string PersonalEffects = "personal_effects";

    /// <summary><c>temporary_export</c></summary>
    public const string TemporaryExport = "temporary_export";

    /// <summary><c>not_sold</c></summary>
    public const string NotSold = "not_sold";

    /// <summary><c>intra_company_transfer</c></summary>
    public const string IntraCompanyTransfer = "intra_company_transfer";
}

/// <summary>Where an order stands on its customs declaration.</summary>
public static class CustomsStatus
{
    /// <summary><c>not_required</c></summary>
    public const string NotRequired = "not_required";

    /// <summary><c>missing</c></summary>
    public const string Missing = "missing";

    /// <summary><c>complete</c></summary>
    public const string Complete = "complete";
}

/// <summary>Who pays import taxes and duties: <c>dap</c> the consignee on delivery, <c>ddp</c> the shipper with the order.</summary>
public static class Incoterm
{
    /// <summary><c>dap</c></summary>
    public const string Dap = "dap";

    /// <summary><c>ddp</c></summary>
    public const string Ddp = "ddp";
}

/// <summary>File type of a label. <c>qr</c> is the code that is scanned when you drop off without a printer.</summary>
public static class LabelFormat
{
    /// <summary><c>pdf</c></summary>
    public const string Pdf = "pdf";

    /// <summary><c>zpl</c></summary>
    public const string Zpl = "zpl";

    /// <summary><c>qr</c></summary>
    public const string Qr = "qr";
}

/// <summary>Paper size of a PDF label.</summary>
public static class LabelSize
{
    /// <summary><c>A4</c></summary>
    public const string A4 = "A4";

    /// <summary><c>A5</c></summary>
    public const string A5 = "A5";

    /// <summary><c>A6</c></summary>
    public const string A6 = "A6";
}

/// <summary>Where an order was made.</summary>
public static class OrderSource
{
    /// <summary><c>web</c></summary>
    public const string Web = "web";

    /// <summary><c>api</c></summary>
    public const string Api = "api";

    /// <summary><c>woocommerce</c></summary>
    public const string Woocommerce = "woocommerce";

    /// <summary><c>prestashop</c></summary>
    public const string Prestashop = "prestashop";

    /// <summary><c>shopify</c></summary>
    public const string Shopify = "shopify";

    /// <summary><c>etsy</c></summary>
    public const string Etsy = "etsy";

    /// <summary><c>bigcommerce</c></summary>
    public const string Bigcommerce = "bigcommerce";

    /// <summary><c>odoo</c></summary>
    public const string Odoo = "odoo";

    /// <summary><c>ebay</c></summary>
    public const string Ebay = "ebay";

    /// <summary><c>magento</c></summary>
    public const string Magento = "magento";

    /// <summary><c>opencart</c></summary>
    public const string Opencart = "opencart";

    /// <summary><c>wix</c></summary>
    public const string Wix = "wix";
}

/// <summary>Where an order stands. <c>draft</c> is not paid yet, <c>in_queue</c> is paid and being booked, <c>new</c> is booked.</summary>
public static class OrderStatus
{
    /// <summary><c>draft</c></summary>
    public const string Draft = "draft";

    /// <summary><c>in_queue</c></summary>
    public const string InQueue = "in_queue";

    /// <summary><c>new</c></summary>
    public const string New = "new";

    /// <summary><c>in_transit</c></summary>
    public const string InTransit = "in_transit";

    /// <summary><c>partially_completed</c></summary>
    public const string PartiallyCompleted = "partially_completed";

    /// <summary><c>completed</c></summary>
    public const string Completed = "completed";

    /// <summary><c>rejected</c></summary>
    public const string Rejected = "rejected";

    /// <summary><c>cancelled</c></summary>
    public const string Cancelled = "cancelled";

    /// <summary><c>refunded</c></summary>
    public const string Refunded = "refunded";
}

/// <summary>What is sent.</summary>
public static class PackageType
{
    /// <summary><c>parcel</c></summary>
    public const string Parcel = "parcel";

    /// <summary><c>pallet</c></summary>
    public const string Pallet = "pallet";
}

/// <summary>Where one parcel stands. <c>delivery_ready</c> is out for delivery; <c>completed</c> is delivered.</summary>
public static class ParcelStatus
{
    /// <summary><c>draft</c></summary>
    public const string Draft = "draft";

    /// <summary><c>in_queue</c></summary>
    public const string InQueue = "in_queue";

    /// <summary><c>new</c></summary>
    public const string New = "new";

    /// <summary><c>prepared</c></summary>
    public const string Prepared = "prepared";

    /// <summary><c>accepted</c></summary>
    public const string Accepted = "accepted";

    /// <summary><c>in_transit</c></summary>
    public const string InTransit = "in_transit";

    /// <summary><c>delivery_ready</c></summary>
    public const string DeliveryReady = "delivery_ready";

    /// <summary><c>completed</c></summary>
    public const string Completed = "completed";

    /// <summary><c>cancelled</c></summary>
    public const string Cancelled = "cancelled";

    /// <summary><c>refunded</c></summary>
    public const string Refunded = "refunded";

    /// <summary><c>problem</c></summary>
    public const string Problem = "problem";

    /// <summary><c>refund_failed</c></summary>
    public const string RefundFailed = "refund_failed";
}

/// <summary>Where refunded money goes: the Ecoparcel balance, or the card that paid.</summary>
public static class RefundTo
{
    /// <summary><c>balance</c></summary>
    public const string Balance = "balance";

    /// <summary><c>card</c></summary>
    public const string Card = "card";
}

/// <summary>Kind of service point.</summary>
public static class ServicePointType
{
    /// <summary><c>locker</c></summary>
    public const string Locker = "locker";

    /// <summary><c>shop</c></summary>
    public const string Shop = "shop";

    /// <summary><c>post_office</c></summary>
    public const string PostOffice = "post_office";

    /// <summary><c>warehouse</c></summary>
    public const string Warehouse = "warehouse";
}

/// <summary>The version of a service: the cheapest, the fast one, or the one that needs no printer.</summary>
public static class ServiceVariant
{
    /// <summary><c>economy</c></summary>
    public const string Economy = "economy";

    /// <summary><c>express</c></summary>
    public const string Express = "express";

    /// <summary><c>no_printer</c></summary>
    public const string NoPrinter = "no_printer";
}

/// <summary>Kind of tax identifier.</summary>
public static class TaxIdType
{
    /// <summary><c>eori</c></summary>
    public const string Eori = "eori";

    /// <summary><c>vat</c></summary>
    public const string Vat = "vat";

    /// <summary><c>ioss</c></summary>
    public const string Ioss = "ioss";

    /// <summary><c>voec</c></summary>
    public const string Voec = "voec";

    /// <summary><c>personal_id</c></summary>
    public const string PersonalId = "personal_id";
}

/// <summary>How the parcel is handed over and delivered. A locker is any self-service locker or parcel shop.</summary>
public static class TransportationType
{
    /// <summary><c>door_to_door</c></summary>
    public const string DoorToDoor = "door_to_door";

    /// <summary><c>door_to_locker</c></summary>
    public const string DoorToLocker = "door_to_locker";

    /// <summary><c>locker_to_locker</c></summary>
    public const string LockerToLocker = "locker_to_locker";

    /// <summary><c>locker_to_door</c></summary>
    public const string LockerToDoor = "locker_to_door";
}

/// <summary>Why a transportation type is missing from a quote.</summary>
public static class UnavailableReason
{
    /// <summary><c>route_not_served</c></summary>
    public const string RouteNotServed = "route_not_served";

    /// <summary><c>postcode_not_served</c></summary>
    public const string PostcodeNotServed = "postcode_not_served";

    /// <summary><c>too_heavy</c></summary>
    public const string TooHeavy = "too_heavy";

    /// <summary><c>too_large</c></summary>
    public const string TooLarge = "too_large";

    /// <summary><c>too_many_parcels</c></summary>
    public const string TooManyParcels = "too_many_parcels";

    /// <summary><c>package_type_not_served</c></summary>
    public const string PackageTypeNotServed = "package_type_not_served";

    /// <summary><c>business_only</c></summary>
    public const string BusinessOnly = "business_only";
}

/// <summary>Events a webhook endpoint can receive.</summary>
public static class WebhookEventType
{
    /// <summary><c>order.paid</c></summary>
    public const string OrderPaid = "order.paid";

    /// <summary><c>order.booked</c></summary>
    public const string OrderBooked = "order.booked";

    /// <summary><c>label.ready</c></summary>
    public const string LabelReady = "label.ready";

    /// <summary><c>tracking.updated</c></summary>
    public const string TrackingUpdated = "tracking.updated";

    /// <summary><c>order.delivered</c></summary>
    public const string OrderDelivered = "order.delivered";

    /// <summary><c>order.cancelled</c></summary>
    public const string OrderCancelled = "order.cancelled";

    /// <summary><c>order.refunded</c></summary>
    public const string OrderRefunded = "order.refunded";

    /// <summary><c>surcharge.added</c></summary>
    public const string SurchargeAdded = "surcharge.added";
}

/// <summary>An address to save in My Addresses.</summary>
public sealed class AddressCreate
{
    /// <summary>Street, house and flat in one line.</summary>
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public required string City { get; init; }

    /// <summary>Person the courier asks for.</summary>
    [JsonPropertyName("contact_name")]
    public required string ContactName { get; init; }

    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>Email address.</summary>
    [JsonPropertyName("email")]
    public required string Email { get; init; }

    /// <summary>Phone number. Without a country code it is read as a number of <c>country</c>.</summary>
    [JsonPropertyName("phone")]
    public required string Phone { get; init; }

    /// <summary>Postcode as written locally.</summary>
    [JsonPropertyName("postcode")]
    public required string Postcode { get; init; }

    /// <summary>Company name.</summary>
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>County or region, where the country uses one.</summary>
    [JsonPropertyName("county")]
    public string? County { get; init; }

    /// <summary>Mark it as the default recipient. The one before stops being it.</summary>
    [JsonPropertyName("is_default_recipient")]
    public bool? IsDefaultRecipient { get; init; }

    /// <summary>Make it the sender of every order that names none. The one before stops being it.</summary>
    [JsonPropertyName("is_default_sender")]
    public bool? IsDefaultSender { get; init; }
}

/// <summary>What to change on a saved address. What you leave out stays; an empty text clears <c>company</c> or <c>county</c>.</summary>
public sealed class AddressUpdate
{
    /// <summary>Street, house and flat in one line.</summary>
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>Company name.</summary>
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>Person the courier asks for.</summary>
    [JsonPropertyName("contact_name")]
    public string? ContactName { get; init; }

    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    /// <summary>County or region, where the country uses one.</summary>
    [JsonPropertyName("county")]
    public string? County { get; init; }

    /// <summary>Email address.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary><c>true</c> marks it as the default recipient. The one before stops being it.</summary>
    [JsonPropertyName("is_default_recipient")]
    public bool? IsDefaultRecipient { get; init; }

    /// <summary><c>true</c> makes it the sender of every order that names none. The one before stops being it.</summary>
    [JsonPropertyName("is_default_sender")]
    public bool? IsDefaultSender { get; init; }

    /// <summary>Phone number. Without a country code it is read as a number of <c>country</c>.</summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>Postcode as written locally.</summary>
    [JsonPropertyName("postcode")]
    public string? Postcode { get; init; }
}

/// <summary>The whole declaration. It replaces an earlier one.</summary>
public sealed class CustomsInput
{
    /// <summary>The importer.</summary>
    [JsonPropertyName("consignee")]
    public required CustomsPartyInput Consignee { get; init; }

    /// <summary>ContentsType. Known values: <see cref="T:Ecoparcel.Sdk.ContentsType"/>.</summary>
    [JsonPropertyName("contents_type")]
    public required string ContentsType { get; init; }

    /// <summary>Every kind of goods.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<CustomsItemInput> Items { get; init; }

    /// <summary>The exporter.</summary>
    [JsonPropertyName("shipper")]
    public required CustomsPartyInput Shipper { get; init; }

    /// <summary>Who pays import taxes and duties. Known values: <see cref="T:Ecoparcel.Sdk.Incoterm"/>.</summary>
    [JsonPropertyName("incoterm")]
    public string? Incoterm { get; init; }
}

/// <summary>One kind of goods in one parcel.</summary>
public sealed class CustomsItemInput
{
    /// <summary>What it is, in English.</summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>Customs tariff number of 6, 8 or 10 digits.</summary>
    [JsonPropertyName("hs_code")]
    public required string HsCode { get; init; }

    /// <summary>Weight of all pieces in kilograms, without packaging.</summary>
    [JsonPropertyName("net_weight")]
    public required double NetWeight { get; init; }

    /// <summary>Where the goods were made.</summary>
    [JsonPropertyName("origin_country")]
    public required string OriginCountry { get; init; }

    /// <summary>Number of pieces.</summary>
    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    /// <summary>Value of one piece, in the <c>currency</c> of the call. Without one it is EUR.</summary>
    [JsonPropertyName("unit_value")]
    public required string UnitValue { get; init; }

    /// <summary>Barcode number (EAN, UPC).</summary>
    [JsonPropertyName("gtin")]
    public string? Gtin { get; init; }

    /// <summary>The maker's product number.</summary>
    [JsonPropertyName("manufacturer_product_id")]
    public string? ManufacturerProductId { get; init; }

    /// <summary>Your own product number.</summary>
    [JsonPropertyName("merchant_product_id")]
    public string? MerchantProductId { get; init; }

    /// <summary>Which parcel holds it, counted from 0.</summary>
    [JsonPropertyName("parcel_index")]
    public long? ParcelIndex { get; init; }
}

/// <summary>What customs must know about the shipper or the consignee.</summary>
public sealed class CustomsPartyInput
{
    /// <summary>True for a company, false for a private person.</summary>
    [JsonPropertyName("is_company")]
    public required bool IsCompany { get; init; }

    /// <summary>Tax numbers of this party. Left out for the shipper: the ones saved on your account. An empty list declares none.</summary>
    [JsonPropertyName("tax_ids")]
    public IReadOnlyList<TaxIdInput>? TaxIds { get; init; }
}

/// <summary>A product to send. Weight, sizes and value are of one piece.</summary>
public sealed class Item
{
    /// <summary>Its name. The names of the products in a parcel become its <c>description</c>.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>How many pieces.</summary>
    [JsonPropertyName("quantity")]
    public required long Quantity { get; init; }

    /// <summary>Weight of one piece in kilograms.</summary>
    [JsonPropertyName("weight")]
    public required double Weight { get; init; }

    /// <summary>Height of one piece in centimetres.</summary>
    [JsonPropertyName("height")]
    public double? Height { get; init; }

    /// <summary>Length of one piece in centimetres.</summary>
    [JsonPropertyName("length")]
    public double? Length { get; init; }

    /// <summary>Value of one piece, in the <c>currency</c> of the call. Without one it is EUR.</summary>
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>Width of one piece in centimetres.</summary>
    [JsonPropertyName("width")]
    public double? Width { get; init; }
}

/// <summary>The products of one shipment.</summary>
public sealed class ItemsToPack
{
    /// <summary>Every product of the shipment.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Item> Items { get; init; }

    /// <summary>Currency of every <c>value</c> in this call and in its answer. Nothing is converted. Empty means EUR.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }
}

/// <summary>One end of a shipment. The sender needs every field but <c>company</c> and <c>county</c>. So does the recipient when the order is paid; an unpaid order can do with the country.</summary>
public sealed class OrderAddress
{
    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>Street, house and flat in one line.</summary>
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>Company name.</summary>
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>Person the courier asks for.</summary>
    [JsonPropertyName("contact_name")]
    public string? ContactName { get; init; }

    /// <summary>County or region, where the country uses one.</summary>
    [JsonPropertyName("county")]
    public string? County { get; init; }

    /// <summary>Gets the tracking messages.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>Phone number. Without a country code it is read as a number of <c>country</c>.</summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>Postcode as written locally.</summary>
    [JsonPropertyName("postcode")]
    public string? Postcode { get; init; }
}

/// <summary>An empty body cancels and refunds to the balance.</summary>
public sealed class OrderCancel
{
    /// <summary>The fee you agreed to, in EUR. If it is another one now, nothing is cancelled.</summary>
    [JsonPropertyName("expected_fee")]
    public string? ExpectedFee { get; init; }

    /// <summary>Where the money goes. Known values: <see cref="T:Ecoparcel.Sdk.RefundTo"/>.</summary>
    [JsonPropertyName("refund_to")]
    public string? RefundTo { get; init; }
}

/// <summary>A new order. Sender and parcels can be left out when you have a default for them.</summary>
public sealed class OrderCreate
{
    /// <summary>Who receives. Without <c>pay</c> the country is enough and the rest can come later.</summary>
    [JsonPropertyName("consignee")]
    public required OrderAddress Consignee { get; init; }

    /// <summary>Extras to buy with the order. Known values: <see cref="T:Ecoparcel.Sdk.AddOn"/>.</summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<string>? AddOns { get; init; }

    /// <summary>Pickup day. Empty means the first possible one.</summary>
    [JsonPropertyName("collection_date")]
    public string? CollectionDate { get; init; }

    /// <summary>Currency of this call: of every <c>value</c> of <c>parcels</c> and <c>unit_value</c> of <c>customs</c>. We turn them into EUR at our daily rate. Empty means EUR. Prices, <c>expected_total</c> and every charge stay in EUR.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>Declaration for a route out of the EU. Needed before the order is paid.</summary>
    [JsonPropertyName("customs")]
    public CustomsInput? Customs { get; init; }

    /// <summary>The total you showed your customer, in EUR. If the price is no longer this, nothing is charged.</summary>
    [JsonPropertyName("expected_total")]
    public string? ExpectedTotal { get; init; }

    /// <summary>File type of <c>label</c>. Known values: <see cref="T:Ecoparcel.Sdk.LabelFormat"/>.</summary>
    [JsonPropertyName("label_format")]
    public string? LabelFormat { get; init; }

    /// <summary>Paper size of <c>label</c>. Empty means your account's setting. Known values: <see cref="T:Ecoparcel.Sdk.LabelSize"/>.</summary>
    [JsonPropertyName("label_size")]
    public string? LabelSize { get; init; }

    /// <summary>Parcels or pallets. Known values: <see cref="T:Ecoparcel.Sdk.PackageType"/>.</summary>
    [JsonPropertyName("package_type")]
    public string? PackageType { get; init; }

    /// <summary>One entry for every parcel or pallet, at most 20. Needed unless you have a default package in My Packages.</summary>
    [JsonPropertyName("parcels")]
    public IReadOnlyList<Parcel>? Parcels { get; init; }

    /// <summary>Pay now: from your balance, and from your saved card what the balance does not cover. Without it the order is saved unpaid and nothing is charged.</summary>
    [JsonPropertyName("pay")]
    public bool? Pay { get; init; }

    /// <summary>Your own number for the order. It works wherever the order id does, and stops double orders.</summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>Who sends. Needed unless you have a default sender in My Addresses.</summary>
    [JsonPropertyName("shipper")]
    public OrderAddress? Shipper { get; init; }

    /// <summary>How the parcel travels. Known values: <see cref="T:Ecoparcel.Sdk.TransportationType"/>.</summary>
    [JsonPropertyName("transportation_type")]
    public string? TransportationType { get; init; }

    /// <summary><c>economy</c> is the cheapest. Known values: <see cref="T:Ecoparcel.Sdk.ServiceVariant"/>.</summary>
    [JsonPropertyName("variant")]
    public string? Variant { get; init; }

    /// <summary>Wait up to 60 seconds for the label. Send false to get the answer at once and the label later.</summary>
    [JsonPropertyName("wait_for_label")]
    public bool? WaitForLabel { get; init; }
}

/// <summary>How to pay an unpaid order. An empty body pays it as it is.</summary>
public sealed class OrderPay
{
    /// <summary>Where the parcel is collected: an <c>id</c> from <c>GET /service-points</c>.</summary>
    [JsonPropertyName("consignee_point")]
    public string? ConsigneePoint { get; init; }

    /// <summary>The total you showed your customer, in EUR. If the price is no longer this, nothing is charged.</summary>
    [JsonPropertyName("expected_total")]
    public string? ExpectedTotal { get; init; }

    /// <summary>File type of <c>label</c>. Known values: <see cref="T:Ecoparcel.Sdk.LabelFormat"/>.</summary>
    [JsonPropertyName("label_format")]
    public string? LabelFormat { get; init; }

    /// <summary>Paper size of <c>label</c>. Empty means your account's setting. Known values: <see cref="T:Ecoparcel.Sdk.LabelSize"/>.</summary>
    [JsonPropertyName("label_size")]
    public string? LabelSize { get; init; }

    /// <summary>Where the parcel is dropped off: an <c>id</c> from <c>GET /service-points</c>.</summary>
    [JsonPropertyName("shipper_point")]
    public string? ShipperPoint { get; init; }

    /// <summary>Wait up to 60 seconds for the label. Send false to get the answer at once and the label later.</summary>
    [JsonPropertyName("wait_for_label")]
    public bool? WaitForLabel { get; init; }
}

/// <summary>What to change on an unpaid order. What you leave out stays.</summary>
public sealed class OrderUpdate
{
    /// <summary>Replaces the extras; an empty list removes them. Known values: <see cref="T:Ecoparcel.Sdk.AddOn"/>.</summary>
    [JsonPropertyName("add_ons")]
    public IReadOnlyList<string>? AddOns { get; init; }

    /// <summary>Pickup day.</summary>
    [JsonPropertyName("collection_date")]
    public string? CollectionDate { get; init; }

    /// <summary>Replaces the whole address.</summary>
    [JsonPropertyName("consignee")]
    public OrderAddress? Consignee { get; init; }

    /// <summary>Where the parcel is collected: an <c>id</c> from <c>GET /service-points</c>.</summary>
    [JsonPropertyName("consignee_point")]
    public string? ConsigneePoint { get; init; }

    /// <summary>Currency of this call: of every <c>value</c> of <c>parcels</c> and <c>unit_value</c> of <c>customs</c>. We turn them into EUR at our daily rate. Empty means EUR. Prices, <c>expected_total</c> and every charge stay in EUR.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>Replaces the whole declaration.</summary>
    [JsonPropertyName("customs")]
    public CustomsInput? Customs { get; init; }

    /// <summary>Parcels or pallets. Send <c>parcels</c> to match. Known values: <see cref="T:Ecoparcel.Sdk.PackageType"/>.</summary>
    [JsonPropertyName("package_type")]
    public string? PackageType { get; init; }

    /// <summary>Replaces every parcel.</summary>
    [JsonPropertyName("parcels")]
    public IReadOnlyList<Parcel>? Parcels { get; init; }

    /// <summary>Your own number for the order.</summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>Replaces the whole address.</summary>
    [JsonPropertyName("shipper")]
    public OrderAddress? Shipper { get; init; }

    /// <summary>Where the parcel is dropped off: an <c>id</c> from <c>GET /service-points</c>.</summary>
    [JsonPropertyName("shipper_point")]
    public string? ShipperPoint { get; init; }

    /// <summary>How the parcel travels. Known values: <see cref="T:Ecoparcel.Sdk.TransportationType"/>.</summary>
    [JsonPropertyName("transportation_type")]
    public string? TransportationType { get; init; }

    /// <summary><c>economy</c> is the cheapest. Known values: <see cref="T:Ecoparcel.Sdk.ServiceVariant"/>.</summary>
    [JsonPropertyName("variant")]
    public string? Variant { get; init; }
}

/// <summary>A package to save in My Packages.</summary>
public sealed class PackageCreate
{
    /// <summary>Height in centimetres.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Length in centimetres.</summary>
    [JsonPropertyName("length")]
    public required double Length { get; init; }

    /// <summary>Its name.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Weight in kilograms, used when a call names none. At least 1.</summary>
    [JsonPropertyName("weight")]
    public required double Weight { get; init; }

    /// <summary>Width in centimetres.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }

    /// <summary>Make it the default package. The one before stops being it.</summary>
    [JsonPropertyName("is_default")]
    public bool? IsDefault { get; init; }

    /// <summary>Percent of the volume kept for packing material, 0 to 50. Empty means 10.</summary>
    [JsonPropertyName("packing_share")]
    public long? PackingShare { get; init; }

    /// <summary>Value in EUR, used when a call names none. Empty means 1.00.</summary>
    [JsonPropertyName("value")]
    public string? Value { get; init; }
}

/// <summary>What to change on a package. What you leave out stays.</summary>
public sealed class PackageUpdate
{
    /// <summary>Height in centimetres.</summary>
    [JsonPropertyName("height")]
    public double? Height { get; init; }

    /// <summary><c>true</c> makes it the default package. The one before stops being it.</summary>
    [JsonPropertyName("is_default")]
    public bool? IsDefault { get; init; }

    /// <summary>Length in centimetres.</summary>
    [JsonPropertyName("length")]
    public double? Length { get; init; }

    /// <summary>Its name.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Percent of the volume kept for packing material, 0 to 50.</summary>
    [JsonPropertyName("packing_share")]
    public long? PackingShare { get; init; }

    /// <summary>Value in EUR, used when a call names none.</summary>
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>Weight in kilograms, used when a call names none. At least 1.</summary>
    [JsonPropertyName("weight")]
    public double? Weight { get; init; }

    /// <summary>Width in centimetres.</summary>
    [JsonPropertyName("width")]
    public double? Width { get; init; }
}

/// <summary>One parcel or pallet, packaging included. What you leave out comes from your default package in My Packages.</summary>
public sealed class Parcel
{
    /// <summary>What is inside, in a few words.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Height in centimetres.</summary>
    [JsonPropertyName("height")]
    public double? Height { get; init; }

    /// <summary>Length in centimetres.</summary>
    [JsonPropertyName("length")]
    public double? Length { get; init; }

    /// <summary>Value of the contents, in the <c>currency</c> of the call. Without one it is EUR.</summary>
    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>Weight in kilograms.</summary>
    [JsonPropertyName("weight")]
    public double? Weight { get; init; }

    /// <summary>Width in centimetres.</summary>
    [JsonPropertyName("width")]
    public double? Width { get; init; }
}

/// <summary>One end of a shipment. For a price the country is enough, and a postcode makes it exact.</summary>
public sealed class QuoteAddress
{
    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>Street, house and flat in one line.</summary>
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>Company name.</summary>
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>Person the courier asks for.</summary>
    [JsonPropertyName("contact_name")]
    public string? ContactName { get; init; }

    /// <summary>County or region, where the country uses one.</summary>
    [JsonPropertyName("county")]
    public string? County { get; init; }

    /// <summary>Gets the tracking messages.</summary>
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    /// <summary>Phone number. Without a country code it is read as a number of <c>country</c>.</summary>
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    /// <summary>Postcode as written locally.</summary>
    [JsonPropertyName("postcode")]
    public string? Postcode { get; init; }
}

/// <summary>What is sent, from where to where.</summary>
public sealed class QuoteCreate
{
    /// <summary>Where the parcel goes.</summary>
    [JsonPropertyName("consignee")]
    public required QuoteAddress Consignee { get; init; }

    /// <summary>Pickup day. Empty means the first possible one.</summary>
    [JsonPropertyName("collection_date")]
    public string? CollectionDate { get; init; }

    /// <summary>Currency of this call, at our daily rate: every <c>value</c> you send is in it, and so are the prices of the answer. Empty means EUR. <c>expected_total</c> of an order and every charge are in EUR.</summary>
    [JsonPropertyName("currency")]
    public string? Currency { get; init; }

    /// <summary>Parcels or pallets. Known values: <see cref="T:Ecoparcel.Sdk.PackageType"/>.</summary>
    [JsonPropertyName("package_type")]
    public string? PackageType { get; init; }

    /// <summary>One entry for every parcel or pallet, at most 20. Needed unless you have a default package in My Packages.</summary>
    [JsonPropertyName("parcels")]
    public IReadOnlyList<Parcel>? Parcels { get; init; }

    /// <summary>Where it is sent from. Needed unless you have a default sender in My Addresses.</summary>
    [JsonPropertyName("shipper")]
    public QuoteAddress? Shipper { get; init; }

    /// <summary>Only this service. Empty returns all of them. Known values: <see cref="T:Ecoparcel.Sdk.TransportationType"/>.</summary>
    [JsonPropertyName("transportation_type")]
    public string? TransportationType { get; init; }
}

/// <summary>A tax identifier of one party.</summary>
public sealed class TaxIdInput
{
    /// <summary>Kind of number. Known values: <see cref="T:Ecoparcel.Sdk.TaxIdType"/>.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>The number itself.</summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }
}

/// <summary>Where to send events.</summary>
public sealed class WebhookCreate
{
    /// <summary>Events to receive. Known values: <see cref="T:Ecoparcel.Sdk.WebhookEventType"/>.</summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<string> Events { get; init; }

    /// <summary>Public HTTPS address of your server.</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }
}

/// <summary>One end of an order.</summary>
public sealed class Address
{
    /// <summary>Person the courier asks for.</summary>
    [JsonPropertyName("contact_name")]
    public required string ContactName { get; init; }

    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>Email address.</summary>
    [JsonPropertyName("email")]
    public required string Email { get; init; }

    /// <summary>Phone number.</summary>
    [JsonPropertyName("phone")]
    public required string Phone { get; init; }

    /// <summary>Street, house and flat.</summary>
    [JsonPropertyName("address")]
    public string? AddressValue { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>Company name.</summary>
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>County or region.</summary>
    [JsonPropertyName("county")]
    public string? County { get; init; }

    /// <summary>Postcode.</summary>
    [JsonPropertyName("postcode")]
    public string? Postcode { get; init; }
}

/// <summary>Money on the account.</summary>
public sealed class Balance
{
    /// <summary>Current balance; negative while an overdraft is used.</summary>
    [JsonPropertyName("balance")]
    public required Money BalanceValue { get; init; }

    /// <summary>What a payment can use now: the balance plus an unused overdraft.</summary>
    [JsonPropertyName("spendable")]
    public required Money Spendable { get; init; }
}

/// <summary>What cancelling costs now.</summary>
public sealed class CancelTerms
{
    /// <summary>What cancelling costs.</summary>
    [JsonPropertyName("fee")]
    public required Money Fee { get; init; }

    /// <summary>What you get back.</summary>
    [JsonPropertyName("refund")]
    public required Money Refund { get; init; }
}

/// <summary>What came of a cancellation.</summary>
public sealed class Cancellation
{
    /// <summary><c>waiting_for_courier</c>: send the same call later to get the refund. Known values: <see cref="T:Ecoparcel.Sdk.CancellationState"/>.</summary>
    [JsonPropertyName("cancellation")]
    public required string CancellationValue { get; init; }

    /// <summary>What was kept back.</summary>
    [JsonPropertyName("fee")]
    public required Money Fee { get; init; }

    /// <summary>Order id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>What you got back. Empty while nothing was refunded.</summary>
    [JsonPropertyName("refund")]
    public Money? Refund { get; init; }

    /// <summary>Where the money went. A card refund that is not possible stays on the balance. Known values: <see cref="T:Ecoparcel.Sdk.RefundTo"/>.</summary>
    [JsonPropertyName("refunded_to")]
    public string? RefundedTo { get; init; }
}

/// <summary>A parcel your products travel in. Send its size, weight, <c>description</c> and <c>value</c> as one entry of <c>parcels</c> in a price or an order, with the same <c>currency</c>.</summary>
public sealed class EstimatedParcel
{
    /// <summary>Height in centimetres.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Length in centimetres.</summary>
    [JsonPropertyName("length")]
    public required double Length { get; init; }

    /// <summary>Weight of all its products in kilograms.</summary>
    [JsonPropertyName("weight")]
    public required double Weight { get; init; }

    /// <summary>Width in centimetres.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }

    /// <summary>What is inside, from the names of the products.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Name of that package.</summary>
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>Id of the package of My Packages it is in. Empty for a size of its own.</summary>
    [JsonPropertyName("package")]
    public string? Package { get; init; }

    /// <summary>Value of all its products, in the <c>currency</c> of the call. Without one it is EUR. When no product has a value above 0 it is the one of your default package, or empty: the order then fills it in.</summary>
    [JsonPropertyName("value")]
    public string? Value { get; init; }
}

/// <summary>How we would pack your products.</summary>
public sealed class EstimatedParcels
{
    /// <summary>Every parcel of the shipment.</summary>
    [JsonPropertyName("parcels")]
    public required IReadOnlyList<EstimatedParcel> Parcels { get; init; }
}

/// <summary>An address on the map. What the map does not know is empty.</summary>
public sealed class FoundAddress
{
    /// <summary>The whole address in one line, to show in a list.</summary>
    [JsonPropertyName("label")]
    public required string Label { get; init; }

    /// <summary>Latitude.</summary>
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }

    /// <summary>Longitude.</summary>
    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }

    /// <summary>Street and number.</summary>
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    /// <summary>Postcode.</summary>
    [JsonPropertyName("postcode")]
    public string? Postcode { get; init; }
}

/// <summary>The addresses that match, best match first.</summary>
public sealed class FoundAddresses
{
    /// <summary>Best match first. Empty when nothing matches.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<FoundAddress> Items { get; init; }
}

/// <summary>The label can be downloaded.</summary>
public sealed class LabelReadyEvent : IWebhookEvent
{
    /// <summary>The order after the change.</summary>
    [JsonPropertyName("data")]
    public required Order Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>An amount with its currency.</summary>
public sealed class Money
{
    /// <summary>Decimal string with two decimals.</summary>
    [JsonPropertyName("amount")]
    public required string Amount { get; init; }

    /// <summary>ISO 4217 currency code. Prices and payments are in EUR.</summary>
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "EUR";
}

/// <summary>The full order.</summary>
public sealed class Order
{
    /// <summary>Extras bought with the order. Known values: <see cref="T:Ecoparcel.Sdk.AddOn"/>.</summary>
    [JsonPropertyName("add_ons")]
    public required IReadOnlyList<string> AddOns { get; init; }

    /// <summary>Who receives.</summary>
    [JsonPropertyName("consignee")]
    public required Address Consignee { get; init; }

    /// <summary>When the order was made.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary><c>missing</c> means the order needs <c>customs</c> before it can be paid. Known values: <see cref="T:Ecoparcel.Sdk.CustomsStatus"/>.</summary>
    [JsonPropertyName("customs_status")]
    public required string CustomsStatus { get; init; }

    /// <summary>Order id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>True when the label can be downloaded.</summary>
    [JsonPropertyName("is_label_ready")]
    public required bool IsLabelReady { get; init; }

    /// <summary>True once the order is paid.</summary>
    [JsonPropertyName("is_paid")]
    public required bool IsPaid { get; init; }

    /// <summary>Parcels or pallets. Known values: <see cref="T:Ecoparcel.Sdk.PackageType"/>.</summary>
    [JsonPropertyName("package_type")]
    public required string PackageType { get; init; }

    /// <summary>Every parcel.</summary>
    [JsonPropertyName("parcels")]
    public required IReadOnlyList<OrderParcel> Parcels { get; init; }

    /// <summary>Total with extras and fees.</summary>
    [JsonPropertyName("price")]
    public required Price Price { get; init; }

    /// <summary>Who sends.</summary>
    [JsonPropertyName("shipper")]
    public required Address Shipper { get; init; }

    /// <summary>Where the order stands. Known values: <see cref="T:Ecoparcel.Sdk.OrderStatus"/>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>How the parcel travels. Known values: <see cref="T:Ecoparcel.Sdk.TransportationType"/>.</summary>
    [JsonPropertyName("transportation_type")]
    public required string TransportationType { get; init; }

    /// <summary>Version of the service. An express order reads as <c>economy</c>. Known values: <see cref="T:Ecoparcel.Sdk.ServiceVariant"/>.</summary>
    [JsonPropertyName("variant")]
    public required string Variant { get; init; }

    /// <summary>What cancelling costs now. Empty when the order cannot be cancelled.</summary>
    [JsonPropertyName("cancel")]
    public CancelTerms? Cancel { get; init; }

    /// <summary>Pickup or drop-off day.</summary>
    [JsonPropertyName("collection_date")]
    public string? CollectionDate { get; init; }

    /// <summary>Only for an unpaid order: the days the courier can come. Change <c>collection_date</c> to one of them.</summary>
    [JsonPropertyName("collection_dates")]
    public IReadOnlyList<string> CollectionDates { get; init; } = [];

    /// <summary>Only when the recipient uses a locker or parcel shop: where to collect it.</summary>
    [JsonPropertyName("consignee_point")]
    public OrderPoint? ConsigneePoint { get; init; }

    /// <summary>Expected delivery day.</summary>
    [JsonPropertyName("estimated_delivery_date")]
    public string? EstimatedDeliveryDate { get; init; }

    /// <summary>Your own number for the order.</summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>Only when the sender uses a locker or parcel shop: where to drop the parcel off.</summary>
    [JsonPropertyName("shipper_point")]
    public OrderPoint? ShipperPoint { get; init; }

    /// <summary>Only for a paid order: the tracking page to share with the recipient.</summary>
    [JsonPropertyName("tracking_url")]
    public string? TrackingUrl { get; init; }

    /// <summary>Only when there is something to know about the call you just made.</summary>
    [JsonPropertyName("warnings")]
    public IReadOnlyList<string> Warnings { get; init; } = [];
}

/// <summary>An order was booked.</summary>
public sealed class OrderBookedEvent : IWebhookEvent
{
    /// <summary>The order after the change.</summary>
    [JsonPropertyName("data")]
    public required Order Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>An order was cancelled.</summary>
public sealed class OrderCancelledEvent : IWebhookEvent
{
    /// <summary>The order after the change.</summary>
    [JsonPropertyName("data")]
    public required Order Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>Every parcel of the order was delivered.</summary>
public sealed class OrderDeliveredEvent : IWebhookEvent
{
    /// <summary>The tracking after the change.</summary>
    [JsonPropertyName("data")]
    public required Tracking Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>An order was paid.</summary>
public sealed class OrderPaidEvent : IWebhookEvent
{
    /// <summary>The order after the change.</summary>
    [JsonPropertyName("data")]
    public required Order Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>One parcel of an order.</summary>
public sealed class OrderParcel
{
    /// <summary>What is inside.</summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>Height in centimetres.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Parcel id. It can be tracked too.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Length in centimetres.</summary>
    [JsonPropertyName("length")]
    public required double Length { get; init; }

    /// <summary>Where the parcel stands. Known values: <see cref="T:Ecoparcel.Sdk.ParcelStatus"/>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Value of the contents.</summary>
    [JsonPropertyName("value")]
    public required Money Value { get; init; }

    /// <summary>Weight in kilograms.</summary>
    [JsonPropertyName("weight")]
    public required double Weight { get; init; }

    /// <summary>Width in centimetres.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }

    /// <summary>Code that opens the locker for the sender.</summary>
    [JsonPropertyName("dropoff_code")]
    public string? DropoffCode { get; init; }
}

/// <summary>The locker or parcel shop of an order.</summary>
public sealed class OrderPoint
{
    /// <summary>The whole address in one line.</summary>
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>Its id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Its name.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}

/// <summary>What you need after creating or paying an order. The rest is in <c>GET /orders/{order}</c>.</summary>
public sealed class OrderReceipt
{
    /// <summary>Order id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>True once the order is paid.</summary>
    [JsonPropertyName("is_paid")]
    public required bool IsPaid { get; init; }

    /// <summary>Total with extras and fees.</summary>
    [JsonPropertyName("price")]
    public required Price Price { get; init; }

    /// <summary>Where the order stands. Known values: <see cref="T:Ecoparcel.Sdk.OrderStatus"/>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Pickup or drop-off day.</summary>
    [JsonPropertyName("collection_date")]
    public string? CollectionDate { get; init; }

    /// <summary>Only for an unpaid order: the days the courier can come. Change <c>collection_date</c> to one of them.</summary>
    [JsonPropertyName("collection_dates")]
    public IReadOnlyList<string> CollectionDates { get; init; } = [];

    /// <summary>Only when the recipient uses a locker or parcel shop: where to collect it.</summary>
    [JsonPropertyName("consignee_point")]
    public OrderPoint? ConsigneePoint { get; init; }

    /// <summary>The label file as base64. Only for a paid order whose label was ready in time: later it is in <c>GET /orders/{order}/label</c>.</summary>
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>Your own number for the order.</summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }

    /// <summary>Only when the sender uses a locker or parcel shop: where to drop the parcel off.</summary>
    [JsonPropertyName("shipper_point")]
    public OrderPoint? ShipperPoint { get; init; }

    /// <summary>Only for a paid order: the tracking page to share with the recipient.</summary>
    [JsonPropertyName("tracking_url")]
    public string? TrackingUrl { get; init; }

    /// <summary>Only when there is something to know about the call you just made.</summary>
    [JsonPropertyName("warnings")]
    public IReadOnlyList<string> Warnings { get; init; } = [];
}

/// <summary>Money for an order was paid back.</summary>
public sealed class OrderRefundedEvent : IWebhookEvent
{
    /// <summary>The refund.</summary>
    [JsonPropertyName("data")]
    public required Refund Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>An order as a list shows it.</summary>
public sealed class OrderSummary
{
    /// <summary>When the order was made.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>Country it is sent to.</summary>
    [JsonPropertyName("destination_country")]
    public required string DestinationCountry { get; init; }

    /// <summary>Order id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>True once the order is paid.</summary>
    [JsonPropertyName("is_paid")]
    public required bool IsPaid { get; init; }

    /// <summary>Total with extras and fees.</summary>
    [JsonPropertyName("price")]
    public required Price Price { get; init; }

    /// <summary>Where the order was made. Known values: <see cref="T:Ecoparcel.Sdk.OrderSource"/>.</summary>
    [JsonPropertyName("source")]
    public required string Source { get; init; }

    /// <summary>Where the order stands. Known values: <see cref="T:Ecoparcel.Sdk.OrderStatus"/>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>How the parcel travels. Known values: <see cref="T:Ecoparcel.Sdk.TransportationType"/>.</summary>
    [JsonPropertyName("transportation_type")]
    public required string TransportationType { get; init; }

    /// <summary>Pickup or drop-off day.</summary>
    [JsonPropertyName("collection_date")]
    public string? CollectionDate { get; init; }

    /// <summary>Who receives.</summary>
    [JsonPropertyName("consignee_name")]
    public string? ConsigneeName { get; init; }

    /// <summary>Your own number for the order.</summary>
    [JsonPropertyName("reference")]
    public string? Reference { get; init; }
}

/// <summary>A package of My Packages.</summary>
public sealed class Package
{
    /// <summary>Height in centimetres.</summary>
    [JsonPropertyName("height")]
    public required double Height { get; init; }

    /// <summary>Package id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>True for the default package.</summary>
    [JsonPropertyName("is_default")]
    public required bool IsDefault { get; init; }

    /// <summary>Length in centimetres.</summary>
    [JsonPropertyName("length")]
    public required double Length { get; init; }

    /// <summary>Its name.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Percent of the volume kept for packing material.</summary>
    [JsonPropertyName("packing_share")]
    public required long PackingShare { get; init; }

    /// <summary>Value in EUR, used when a call names none.</summary>
    [JsonPropertyName("value")]
    public required string Value { get; init; }

    /// <summary>Weight in kilograms, used when a call names none.</summary>
    [JsonPropertyName("weight")]
    public required double Weight { get; init; }

    /// <summary>Width in centimetres.</summary>
    [JsonPropertyName("width")]
    public required double Width { get; init; }
}

/// <summary>Every package of the account.</summary>
public sealed class PackageList
{
    /// <summary>The default one first, then the newest.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Package> Items { get; init; }
}

/// <summary>The way of one parcel.</summary>
public sealed class ParcelTracking
{
    /// <summary>Newest first.</summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<TrackingEvent> Events { get; init; }

    /// <summary>Parcel id.</summary>
    [JsonPropertyName("parcel_id")]
    public required string ParcelId { get; init; }

    /// <summary>Where the parcel stands. Known values: <see cref="T:Ecoparcel.Sdk.ParcelStatus"/>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
}

/// <summary>A price with its VAT shown apart.</summary>
public sealed class Price
{
    /// <summary>Price without VAT.</summary>
    [JsonPropertyName("net")]
    public required string Net { get; init; }

    /// <summary>What is charged: net plus VAT.</summary>
    [JsonPropertyName("total")]
    public required string Total { get; init; }

    /// <summary>VAT part of the total.</summary>
    [JsonPropertyName("vat")]
    public required string Vat { get; init; }

    /// <summary>ISO 4217 currency code.</summary>
    [JsonPropertyName("currency")]
    public string Currency { get; init; } = "EUR";
}

/// <summary>The prices of this moment. No order is made.</summary>
public sealed class Quote
{
    /// <summary>True when the order will need <c>customs</c>.</summary>
    [JsonPropertyName("customs_required")]
    public required bool CustomsRequired { get; init; }

    /// <summary>Cheapest first.</summary>
    [JsonPropertyName("services")]
    public required IReadOnlyList<QuotedService> Services { get; init; }

    /// <summary>What this shipment cannot be sent with, and why.</summary>
    [JsonPropertyName("unavailable")]
    public required IReadOnlyList<UnavailableService> Unavailable { get; init; }
}

/// <summary>An extra and its price for this shipment.</summary>
public sealed class QuotedAddOn
{
    /// <summary>Send this in <c>add_ons</c> of the order. Known values: <see cref="T:Ecoparcel.Sdk.AddOn"/>.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>Name to show.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Price for the whole shipment.</summary>
    [JsonPropertyName("price")]
    public required Price Price { get; init; }
}

/// <summary>One service with its full price.</summary>
public sealed class QuotedService
{
    /// <summary>Extras you can add to the order.</summary>
    [JsonPropertyName("add_ons")]
    public required IReadOnlyList<QuotedAddOn> AddOns { get; init; }

    /// <summary>Expected delivery when collected on that day.</summary>
    [JsonPropertyName("estimated_delivery_date")]
    public required string EstimatedDeliveryDate { get; init; }

    /// <summary>First day we can take the parcels.</summary>
    [JsonPropertyName("first_collection_date")]
    public required string FirstCollectionDate { get; init; }

    /// <summary>Who can pay import taxes. Empty when the route needs no customs. Known values: <see cref="T:Ecoparcel.Sdk.Incoterm"/>.</summary>
    [JsonPropertyName("incoterms")]
    public required IReadOnlyList<string> Incoterms { get; init; }

    /// <summary>Price of all parcels, without extras.</summary>
    [JsonPropertyName("price")]
    public required Price Price { get; init; }

    /// <summary>True when the sender must print a label.</summary>
    [JsonPropertyName("printer_required")]
    public required bool PrinterRequired { get; init; }

    /// <summary>Most working days on the way.</summary>
    [JsonPropertyName("transit_days_max")]
    public required long TransitDaysMax { get; init; }

    /// <summary>Fewest working days on the way.</summary>
    [JsonPropertyName("transit_days_min")]
    public required long TransitDaysMin { get; init; }

    /// <summary>Send this in the order. Known values: <see cref="T:Ecoparcel.Sdk.TransportationType"/>.</summary>
    [JsonPropertyName("transportation_type")]
    public required string TransportationType { get; init; }

    /// <summary>Send this in the order. <c>economy</c> is the cheapest. Known values: <see cref="T:Ecoparcel.Sdk.ServiceVariant"/>.</summary>
    [JsonPropertyName("variant")]
    public required string Variant { get; init; }
}

/// <summary>Money of one parcel that was paid back.</summary>
public sealed class Refund
{
    /// <summary>Order id.</summary>
    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    /// <summary>The refunded parcel.</summary>
    [JsonPropertyName("parcel_id")]
    public required string ParcelId { get; init; }

    /// <summary>What was paid back, before the fee.</summary>
    [JsonPropertyName("refund")]
    public required Money RefundValue { get; init; }

    /// <summary>The cancellation fee, taken from the balance. Empty when there was none.</summary>
    [JsonPropertyName("fee")]
    public Money? Fee { get; init; }
}

/// <summary>An address of My Addresses.</summary>
public sealed class SavedAddress
{
    /// <summary>Street, house and flat.</summary>
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public required string City { get; init; }

    /// <summary>Person the courier asks for.</summary>
    [JsonPropertyName("contact_name")]
    public required string ContactName { get; init; }

    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>Email address.</summary>
    [JsonPropertyName("email")]
    public required string Email { get; init; }

    /// <summary>Address id.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>True for the default recipient.</summary>
    [JsonPropertyName("is_default_recipient")]
    public required bool IsDefaultRecipient { get; init; }

    /// <summary>True for the sender of every order that names none.</summary>
    [JsonPropertyName("is_default_sender")]
    public required bool IsDefaultSender { get; init; }

    /// <summary>Phone number.</summary>
    [JsonPropertyName("phone")]
    public required string Phone { get; init; }

    /// <summary>Postcode.</summary>
    [JsonPropertyName("postcode")]
    public required string Postcode { get; init; }

    /// <summary>Company name.</summary>
    [JsonPropertyName("company")]
    public string? Company { get; init; }

    /// <summary>County or region.</summary>
    [JsonPropertyName("county")]
    public string? County { get; init; }
}

/// <summary>A locker or parcel shop.</summary>
public sealed class ServicePoint
{
    /// <summary>Street and number.</summary>
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>City.</summary>
    [JsonPropertyName("city")]
    public required string City { get; init; }

    /// <summary>Two-letter country code.</summary>
    [JsonPropertyName("country")]
    public required string Country { get; init; }

    /// <summary>Send this as <c>shipper_point</c> or <c>consignee_point</c>.</summary>
    [JsonPropertyName("id")]
    public required string Id { get; init; }

    /// <summary>Latitude.</summary>
    [JsonPropertyName("latitude")]
    public required double Latitude { get; init; }

    /// <summary>Longitude.</summary>
    [JsonPropertyName("longitude")]
    public required double Longitude { get; init; }

    /// <summary>Its name.</summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>Postcode.</summary>
    [JsonPropertyName("postcode")]
    public required string Postcode { get; init; }

    /// <summary>Kind of point. Known values: <see cref="T:Ecoparcel.Sdk.ServicePointType"/>.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }

    /// <summary>Often opening hours or how to find it.</summary>
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>Kilometres from the address of the order, or from the spot you sent.</summary>
    [JsonPropertyName("distance_km")]
    public double? DistanceKm { get; init; }
}

/// <summary>The points this order can use, nearest first. A side where the courier comes to the door is empty, and so is one without an address.</summary>
public sealed class ServicePoints
{
    /// <summary>Where the recipient can collect it.</summary>
    [JsonPropertyName("consignee_points")]
    public required IReadOnlyList<ServicePoint> ConsigneePoints { get; init; }

    /// <summary>Where the sender can drop the parcel off.</summary>
    [JsonPropertyName("shipper_points")]
    public required IReadOnlyList<ServicePoint> ShipperPoints { get; init; }
}

/// <summary>An extra charge for a parcel heavier than declared.</summary>
public sealed class Surcharge
{
    /// <summary>Order id.</summary>
    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    /// <summary>Weight that was measured, in kilograms.</summary>
    [JsonPropertyName("audited_weight")]
    public double? AuditedWeight { get; init; }

    /// <summary>Weight in the order, in kilograms.</summary>
    [JsonPropertyName("declared_weight")]
    public double? DeclaredWeight { get; init; }

    /// <summary>The surcharge with VAT.</summary>
    [JsonPropertyName("total")]
    public Money? Total { get; init; }
}

/// <summary>A weight surcharge was added to an order.</summary>
public sealed class SurchargeAddedEvent : IWebhookEvent
{
    /// <summary>The surcharge.</summary>
    [JsonPropertyName("data")]
    public required Surcharge Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>Where a shipment is. Holds no names or street addresses.</summary>
public sealed class Tracking
{
    /// <summary>Country it is sent to.</summary>
    [JsonPropertyName("destination_country")]
    public required string DestinationCountry { get; init; }

    /// <summary>Order id.</summary>
    [JsonPropertyName("order_id")]
    public required string OrderId { get; init; }

    /// <summary>Country it is sent from.</summary>
    [JsonPropertyName("origin_country")]
    public required string OriginCountry { get; init; }

    /// <summary>Every parcel.</summary>
    [JsonPropertyName("parcels")]
    public required IReadOnlyList<ParcelTracking> Parcels { get; init; }

    /// <summary>Where the order stands. Known values: <see cref="T:Ecoparcel.Sdk.OrderStatus"/>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>Planned pickup day.</summary>
    [JsonPropertyName("collection_date")]
    public string? CollectionDate { get; init; }

    /// <summary>Expected delivery day.</summary>
    [JsonPropertyName("estimated_delivery_date")]
    public string? EstimatedDeliveryDate { get; init; }
}

/// <summary>One scan or status change.</summary>
public sealed class TrackingEvent
{
    /// <summary>Ecoparcel event code, the same for every service.</summary>
    [JsonPropertyName("code")]
    public required string Code { get; init; }

    /// <summary>The event in words.</summary>
    [JsonPropertyName("description")]
    public required string Description { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("occurred_at")]
    public required string OccurredAt { get; init; }

    /// <summary>Parcel status after this event. Known values: <see cref="T:Ecoparcel.Sdk.ParcelStatus"/>.</summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>City, when known.</summary>
    [JsonPropertyName("city")]
    public string? City { get; init; }

    /// <summary>A note on the event. Only for your own orders.</summary>
    [JsonPropertyName("comment")]
    public string? Comment { get; init; }

    /// <summary>Where it happened.</summary>
    [JsonPropertyName("country")]
    public string? Country { get; init; }
}

/// <summary>A parcel's tracking status changed.</summary>
public sealed class TrackingUpdatedEvent : IWebhookEvent
{
    /// <summary>The tracking after the change.</summary>
    [JsonPropertyName("data")]
    public required Tracking Data { get; init; }

    /// <summary>When it happened.</summary>
    [JsonPropertyName("timestamp")]
    public required string Timestamp { get; init; }

    /// <summary>Event type.</summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}

/// <summary>A service this shipment cannot be sent with.</summary>
public sealed class UnavailableService
{
    /// <summary>Why, in words.</summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>Why, as a code. Known values: <see cref="T:Ecoparcel.Sdk.UnavailableReason"/>.</summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>The service; empty means all of them. Known values: <see cref="T:Ecoparcel.Sdk.TransportationType"/>.</summary>
    [JsonPropertyName("transportation_type")]
    public string? TransportationType { get; init; }
}

/// <summary>An address events are sent to.</summary>
public sealed partial class Webhook
{
    /// <summary>When it was made.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>Events it receives. Known values: <see cref="T:Ecoparcel.Sdk.WebhookEventType"/>.</summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<string> Events { get; init; }

    /// <summary>False once it failed for days in a row and was switched off. Delete it and create it again.</summary>
    [JsonPropertyName("is_active")]
    public required bool IsActive { get; init; }

    /// <summary>Address events are sent to.</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }
}

/// <summary>Every webhook of the account.</summary>
public sealed class WebhookList
{
    /// <summary>Newest first.</summary>
    [JsonPropertyName("items")]
    public required IReadOnlyList<Webhook> Items { get; init; }
}

/// <summary>A new webhook with its signing secret, which is shown only this once.</summary>
public sealed class WebhookWithSecret
{
    /// <summary>When it was made.</summary>
    [JsonPropertyName("created_at")]
    public required string CreatedAt { get; init; }

    /// <summary>Events it receives. Known values: <see cref="T:Ecoparcel.Sdk.WebhookEventType"/>.</summary>
    [JsonPropertyName("events")]
    public required IReadOnlyList<string> Events { get; init; }

    /// <summary>False once it failed for days in a row and was switched off. Delete it and create it again.</summary>
    [JsonPropertyName("is_active")]
    public required bool IsActive { get; init; }

    /// <summary>Signs every event by the Standard Webhooks scheme. Keep it on your server.</summary>
    [JsonPropertyName("secret")]
    public required string Secret { get; init; }

    /// <summary>Address events are sent to.</summary>
    [JsonPropertyName("url")]
    public required string Url { get; init; }
}
