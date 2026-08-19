# Mohandseen Business Flow

Last updated: 2026-08-15

## Platform Purpose

Mohandseen is being normalized as a building materials marketplace and quote request platform.

Arabic positioning:

> مدينة/منصة رقمية تساعد العملاء على اكتشاف مواد البناء وإرسال طلب شراء أو طلب عرض سعر ومتابعته.

English positioning:

> Building Materials Marketplace & Quote Request Platform.

The legacy application currently behaves less like a completed checkout system and more like a purchase/quote request intake system. The Phase 3 cleanup therefore treats the central workflow as a `QuoteRequest`, while preserving the existing database table and class name `PurchaesRequest` for backward compatibility.

## Existing Workflow Interpretation

The existing project represents:

- Product/material discovery through static product pages.
- Customer purchase/quote request submission.
- Admin review of submitted requests.
- Legacy concepts for suppliers, products, customers, and employees.

It does not currently represent:

- Completed direct ecommerce orders.
- Payment capture.
- Supplier bidding.
- Shipment or fulfillment tracking.

## User Roles

- Anonymous visitor: can browse the public site and submit a quote request.
- Customer: authenticated user role for future customer request tracking.
- Admin: can view and manage customers and quote requests.

Current authorization:

- `PurchaesRequests/Create` is public.
- `PurchaesRequests/Index`, details, edit, and delete require `Admin`.
- Customer CRUD requires `Admin`.

## Product / Material Workflow

Current product discovery is still mostly static, but the domain now supports a more coherent catalog:

- `Category` groups related materials.
- `Product` represents a material/product and can optionally belong to a category.
- Existing legacy product fields are preserved:
  - `productId`
  - `productName`
  - `productPrice`
  - `cutomerid`
- New product fields:
  - `CategoryId`
  - `Unit`
  - `Description`

The next UI/data phase can migrate hard-coded material cards into database-backed categories/products without breaking the current static pages.

## Quote Request Workflow

The core request entity remains mapped to the existing `PurchaesRequests` table.

Preserved legacy request fields:

- `ID_PR`
- `CutomerName`
- `Address`
- `Mobile`
- `Email`
- `Qty`
- `Unit`
- `RequestDate`
- `PayTerms`
- `Notes`

New normalized request fields:

- `RequestNumber`
- `Status`
- `ContactPhone`
- `CustomerUserId`
- `Items`

New request item entity:

- `QuoteRequestItem`
  - `Id`
  - `PurchaesRequestId`
  - `ProductId`
  - `ProductName`
  - `Quantity`
  - `Unit`
  - `Notes`

For compatibility, new requests still populate legacy `Qty` and `Unit` fields with the first requested item, while the normalized item record is stored in `QuoteRequestItems`.

## Status Workflow

The selected statuses are:

- `Pending`: request has been submitted and is waiting for admin review.
- `UnderReview`: admin is reviewing availability, pricing, or supplier details.
- `Quoted`: a quote has been prepared or sent.
- `Accepted`: customer accepted the quote.
- `Rejected`: admin rejected the request or cannot fulfill it.
- `Cancelled`: customer/admin cancelled before completion.
- `Completed`: request is closed after successful handling.

`Draft` was intentionally not added because the current public workflow submits a request directly; there is no saved-cart or draft persistence concept yet.

Typical transitions:

- `Pending` -> `UnderReview`
- `UnderReview` -> `Quoted`
- `Quoted` -> `Accepted`
- `Quoted` -> `Rejected`
- Any active state -> `Cancelled`
- `Accepted` -> `Completed`

The application currently permits admins to set any status. Enforced transition rules can be added later once the admin workflow is more mature.

## Entity Relationships

Current relationships:

- `Category` has many `Product` records.
- `Product` optionally belongs to `Category`.
- `PurchaesRequest` optionally belongs to an Identity user through `CustomerUserId`.
- `PurchaesRequest` has many `QuoteRequestItem` records.
- `QuoteRequestItem` optionally references `Product`.
- `Customer`, `Supplier`, and `Empolyee` remain legacy concepts.

Legacy relationship caveat:

- `Customer.EmployeeId`, `Supplier.EmployeeId`, and `Product.cutomerid` remain as legacy scalar fields. They were not converted to enforced foreign keys in this phase to avoid changing data semantics without more business confirmation.

## Service Boundaries

Controllers now delegate business operations to services:

- `QuoteRequestService`
  - Lists quote requests for admins.
  - Creates public quote requests.
  - Generates request numbers.
  - Maps legacy and normalized request fields.
  - Updates request status, payment terms, and notes.
  - Deletes requests for admin workflows.

- `CustomerService`
  - Lists, creates, updates, and deletes legacy customers through view models.

EF Core remains the data access abstraction. No generic repository layer was added.

## Validation And Overposting Protection

Public request creation uses `CreateQuoteRequestInput`, not the EF entity.

Admin request editing uses `EditQuoteRequestInput`, allowing only:

- `Status`
- `PayTerms`
- `Notes`

Customer create/edit uses `CustomerInput`, not the EF entity.

Server-side validation is provided with data annotations on input models. This prevents public forms from binding database IDs, status, request numbers, user IDs, or navigation properties.

## Permissions

Anonymous:

- Browse public pages.
- Submit a quote request.
- See the submission confirmation page.

Customer:

- Same as anonymous today.
- Prepared for future customer request tracking through `CustomerUserId`.

Admin:

- View all quote requests.
- View request details and normalized items.
- Update request status/payment terms/notes.
- Delete requests.
- Manage legacy customers.

## Database Compatibility

Phase 3 migration is additive:

- Adds request metadata columns to `PurchaesRequests`.
- Adds optional catalog fields to `Products`.
- Adds `Categories`.
- Adds `QuoteRequestItems`.
- Adds nullable relationships where needed.

Existing request/product/customer/supplier/employee tables and data are preserved.

