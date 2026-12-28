-- Business Square data structure, all three phases. PostgreSQL 16
-- A starting point for the technical lead. Tenancy separation ("hybrid") is not decided yet, so it is not included.
-- Every amount is in EGP. Moments are stored in UTC, due dates as dates.
create extension if not exists btree_gist;

-- Phase 1
create table building ( -- Portfolio: A building or mall
  id uuid primary key default gen_random_uuid(),
  code text not null unique,
  name_ar text not null,
  name_en text not null,
  city text not null,
  address_ar text,
  address_en text,
  is_managed boolean not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table building_service ( -- Portfolio: Each service switched on or off for a building
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null,
  service text not null check (service in ('business_centre', 'concierge', 'meeting_rooms', 'hospitality', 'visitors', 'access', 'community')),
  is_on boolean not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (building_id, service)
);
create table floor ( -- Portfolio: A floor of a building
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null,
  number integer not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (building_id, number)
);
create table unit ( -- Portfolio: A space that can be let
  id uuid primary key default gen_random_uuid(),
  code text not null unique,
  floor_id uuid not null,
  area_m2 numeric(12,2) not null,
  delivery_level text not null check (delivery_level in ('fully_finished', 'furnished', 'serviced')),
  physical_status text not null check (physical_status in ('ready', 'maintenance', 'awaiting_inspection')),
  availability text not null check (availability in ('open', 'blocked', 'off_market', 'leased_by_owner', 'paused_by_owner')),
  commercial_status text not null check (commercial_status in ('vacant', 'reserved', 'signed', 'occupied', 'leased')),
  is_published boolean not null,
  price_display text not null check (price_display in ('starting_price', 'on_request')),
  listed_price numeric(14,2) check (listed_price >= 0),
  free_from date,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table unit_photo ( -- Portfolio: A real photo of a unit or building
  id uuid primary key default gen_random_uuid(),
  unit_id uuid,
  building_id uuid,
  file_id uuid not null,
  alt_ar text not null,
  alt_en text not null,
  position integer not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table price_range ( -- Portfolio: Lowest and highest price, with history
  id uuid primary key default gen_random_uuid(),
  unit_id uuid not null,
  lowest numeric(14,2) not null check (lowest >= 0),
  highest numeric(14,2) not null check (highest >= 0),
  valid_from timestamptz not null,
  changed_by uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (highest > lowest)
);
create table lead ( -- Leasing: A request from any source, saved before HubSpot
  id uuid primary key default gen_random_uuid(),
  reference text not null unique,
  name text not null,
  phone text not null,
  email text,
  company text,
  kind text not null check (kind in ('viewing', 'space', 'virtual_office', 'meeting_room', 'contact')),
  unit_id uuid,
  building_id uuid,
  area_m2 numeric(12,2),
  employees integer,
  delivery_level text,
  move_in date,
  source text not null check (source in ('website', 'whatsapp', 'campaign', 'broker', 'referral', 'walk_in')),
  broker_id uuid,
  campaign_id uuid,
  assigned_to uuid,
  first_contact_at timestamptz,
  hubspot_contact_id text,
  hubspot_deal_id text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table campaign ( -- Leasing: An advertising campaign
  id uuid primary key default gen_random_uuid(),
  name text not null,
  channel text not null,
  external_id text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table campaign_cost ( -- Leasing: Cost of a campaign in a month
  id uuid primary key default gen_random_uuid(),
  campaign_id uuid not null,
  month date not null,
  amount numeric(14,2) not null check (amount >= 0),
  entered_by uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (campaign_id, month)
);
create table broker ( -- Leasing: A broker record. No sign-in
  id uuid primary key default gen_random_uuid(),
  name text not null,
  phone text not null,
  code text not null unique,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table viewing ( -- Leasing: A visit to a unit
  id uuid primary key default gen_random_uuid(),
  lead_id uuid not null,
  unit_id uuid not null,
  starts_at timestamptz not null,
  employee_id uuid not null,
  status text not null check (status in ('requested', 'confirmed', 'cancelled', 'done')),
  outcome text check (outcome in ('interested', 'not_suitable', 'did_not_attend')),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table offer ( -- Leasing: An offer, one row for each version
  id uuid primary key default gen_random_uuid(),
  code text not null,
  version integer not null,
  lead_id uuid not null,
  unit_id uuid not null,
  monthly_price numeric(14,2) not null check (monthly_price >= 0),
  term_months integer not null,
  deposit numeric(14,2) not null check (deposit >= 0),
  valid_until date not null,
  status text not null check (status in ('draft', 'waiting', 'approved', 'returned', 'accepted', 'refused', 'expired')),
  submitted_by uuid not null,
  decided_by uuid,
  decided_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (code, version)
);
create table reservation ( -- Leasing: A unit held for an offer
  id uuid primary key default gen_random_uuid(),
  unit_id uuid not null,
  offer_id uuid not null,
  ends_at timestamptz not null,
  released_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table tenant_company ( -- Leasing: A company that rents space
  id uuid primary key default gen_random_uuid(),
  name text not null,
  commercial_register text,
  hubspot_company_id text,
  books_customer_id text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table customer_contract ( -- Leasing: The contract between Business Square and a tenant
  id uuid primary key default gen_random_uuid(),
  code text not null unique,
  offer_id uuid,
  tenant_company_id uuid not null,
  unit_id uuid not null,
  starts_on date not null,
  ends_on date not null,
  monthly_rent numeric(14,2) not null check (monthly_rent >= 0),
  yearly_increase_pct numeric(5,2) check (yearly_increase_pct between 0 and 100),
  notice_months integer,
  use_type_id uuid,
  tax_rate_pct numeric(5,2) check (tax_rate_pct between 0 and 100),
  status text not null check (status in ('draft', 'waiting', 'approved', 'signed', 'active', 'ended', 'terminated')),
  signed_file_id uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (ends_on > starts_on)
);
create table commission ( -- Leasing: A commission to pay or to receive
  id uuid primary key default gen_random_uuid(),
  direction text not null check (direction in ('to_pay', 'to_receive')),
  customer_contract_id uuid,
  fill_contract_id uuid,
  broker_id uuid,
  employee_id uuid,
  owner_id uuid,
  amount numeric(14,2) not null check (amount >= 0),
  due_on date,
  status text not null check (status in ('recorded', 'approved', 'paid')),
  books_id text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (num_nonnulls(broker_id, employee_id, owner_id) = 1),
  check ((direction = 'to_receive') = (owner_id is not null))
);
create table internal_approval ( -- Leasing: A discount, fee waiver or contract exception
  id uuid primary key default gen_random_uuid(),
  kind text not null check (kind in ('discount', 'fee_waiver', 'contract_exception')),
  offer_id uuid,
  contract_id uuid,
  details text not null,
  amount numeric(14,2) check (amount >= 0),
  approver_role text not null,
  requested_by uuid not null,
  status text not null check (status in ('waiting', 'approved', 'returned')),
  decided_by uuid,
  decided_at timestamptz,
  comment text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (status = 'waiting' or (decided_by is not null and decided_at is not null and decided_by <> requested_by))
);
create table approval_route ( -- Leasing: Which role decides which kind
  id uuid primary key default gen_random_uuid(),
  kind text not null unique check (kind in ('discount', 'fee_waiver', 'contract_exception')),
  approver_role text not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table site_proof ( -- Content: Number of locations, area and client logos. Hidden until approved
  id uuid primary key default gen_random_uuid(),
  kind text not null check (kind in ('locations', 'area', 'client_logo')),
  value text,
  file_id uuid,
  is_approved boolean not null,
  approved_by uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (not is_approved or approved_by is not null)
);
create table billing_request ( -- Financial view: A request to create an invoice in Zoho Books
  id uuid primary key default gen_random_uuid(),
  contract_id uuid,
  amount numeric(14,2) not null check (amount >= 0),
  due_on date not null,
  tax_rate_pct numeric(5,2) not null check (tax_rate_pct between 0 and 100),
  status text not null check (status in ('waiting', 'approved', 'failed')),
  error text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table tax_rate ( -- Financial view: Tax for each type of use
  id uuid primary key default gen_random_uuid(),
  name_ar text not null,
  name_en text not null,
  rate_pct numeric(5,2) not null check (rate_pct between 0 and 100),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table app_user ( -- Access: A person who signs in
  id uuid primary key default gen_random_uuid(),
  name text not null,
  email text not null unique,
  phone text,
  kind text not null check (kind in ('employee', 'owner', 'tenant')),
  owner_id uuid,
  tenant_company_id uuid,
  language text not null check (language in ('ar', 'en')),
  is_active boolean not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check ((kind = 'owner') = (owner_id is not null)),
  check ((kind = 'tenant') = (tenant_company_id is not null))
);
create table user_role ( -- Access: Role and scope of an employee
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null,
  role text not null check (role in ('super_admin', 'management', 'branch_manager', 'leasing_manager', 'sales', 'operations_manager', 'finance', 'customer_service')),
  building_id uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table audit_entry ( -- Access: Who changed what and when
  id uuid primary key default gen_random_uuid(),
  user_id uuid,
  record_type text not null,
  record_id uuid not null,
  action text not null,
  old_value jsonb,
  new_value jsonb,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table file ( -- Access: A stored file
  id uuid primary key default gen_random_uuid(),
  storage_key text not null unique,
  mime_type text not null,
  size_bytes integer not null,
  uploaded_by uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table whatsapp_number ( -- Integration: The number of a branch or mall
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null unique,
  phone text not null unique,
  assistant_on boolean not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table conversation ( -- Integration: A WhatsApp conversation
  id uuid primary key default gen_random_uuid(),
  number_id uuid not null,
  lead_id uuid,
  customer_phone text not null,
  handled_by uuid,
  status text not null check (status in ('assistant', 'employee', 'closed')),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table conversation_message ( -- Integration: One message
  id uuid primary key default gen_random_uuid(),
  conversation_id uuid not null,
  sender text not null check (sender in ('customer', 'assistant', 'employee')),
  body text not null,
  sent_at timestamptz not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table outgoing_message ( -- Integration: A record waiting for HubSpot or Zoho Books
  id uuid primary key default gen_random_uuid(),
  system text not null check (system in ('hubspot', 'zoho_books', 'ga4', 'meta')),
  payload jsonb not null,
  status text not null check (status in ('waiting', 'sent', 'failed')),
  attempts integer not null,
  error text,
  next_try_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table unit_event ( -- Integration: Daily numbers of a unit, without names
  id uuid primary key default gen_random_uuid(),
  unit_id uuid not null,
  day date not null,
  views integer not null,
  clicks integer not null,
  whatsapp_clicks integer not null,
  enquiries integer not null,
  viewings integer not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (unit_id, day)
);

-- Phase 2
create table listing_request ( -- Portfolio: A unit sent by a landlord
  id uuid primary key default gen_random_uuid(),
  unit_id uuid not null,
  owner_id uuid not null,
  terms_signed_at timestamptz,
  status text not null check (status in ('draft', 'waiting', 'published', 'returned')),
  comment text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table client_registration ( -- Leasing: A client registered for a Fill owner. Never edited
  id uuid primary key default gen_random_uuid(),
  lead_id uuid not null,
  unit_id uuid not null,
  registered_by uuid not null,
  registered_at timestamptz not null,
  protected_until date not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table owner ( -- Ownership: A person or company that owns property
  id uuid primary key default gen_random_uuid(),
  name text not null,
  phone text not null,
  email text,
  books_contact_id text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table owner_agreement ( -- Ownership: A dated agreement. Its type decides what the owner sees
  id uuid primary key default gen_random_uuid(),
  code text not null unique,
  owner_id uuid not null,
  building_id uuid not null,
  type text not null check (type in ('management', 'lease', 'revenue_sharing', 'fill')),
  starts_on date not null,
  ends_on date not null,
  fee_pct numeric(5,2) check (fee_pct between 0 and 100),
  share_pct numeric(5,2) check (share_pct between 0 and 100),
  monthly_rent numeric(14,2) check (monthly_rent >= 0),
  yearly_increase_pct numeric(5,2) check (yearly_increase_pct between 0 and 100),
  notice_months integer,
  repair_approval_limit numeric(14,2) check (repair_approval_limit >= 0),
  client_protection_months integer,
  signed_file_id uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (ends_on > starts_on)
);
create table commission_rule ( -- Ownership: The two commission rules of a Fill agreement
  id uuid primary key default gen_random_uuid(),
  agreement_id uuid not null,
  applies_to text not null check (applies_to in ('over_one_year', 'one_year_or_less')),
  months_of_rent numeric(12,2) not null,
  due_days integer not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (agreement_id, applies_to)
);
create table fill_contract ( -- Ownership: The signed contract of a Fill owner. It has no link to customer contracts
  id uuid primary key default gen_random_uuid(),
  registration_id uuid not null,
  agreement_id uuid not null,
  unit_id uuid not null,
  starts_on date not null,
  term_months integer not null,
  monthly_rent numeric(14,2) not null check (monthly_rent >= 0),
  signed_file_id uuid not null,
  uploaded_by uuid not null,
  uploaded_at timestamptz not null,
  rule_id uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table fill_offer ( -- Ownership: An offer sent to a Fill owner
  id uuid primary key default gen_random_uuid(),
  registration_id uuid not null,
  offer_id uuid not null,
  status text not null check (status in ('sent', 'accepted', 'refused')),
  answered_by uuid,
  answered_at timestamptz,
  reason text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table price_change_request ( -- Ownership: A new price asked by a Fill owner
  id uuid primary key default gen_random_uuid(),
  unit_id uuid not null,
  requested_price numeric(14,2) not null check (requested_price >= 0),
  status text not null check (status in ('waiting', 'approved', 'declined')),
  decided_by uuid,
  decided_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table owner_approval ( -- Ownership: A request the owner answers once
  id uuid primary key default gen_random_uuid(),
  agreement_id uuid not null,
  kind text not null check (kind in ('repair', 'fit_out', 'signage', 'early_termination')),
  unit_id uuid,
  details_ar text not null,
  details_en text not null,
  cost numeric(14,2) check (cost >= 0),
  status text not null check (status in ('waiting', 'approved', 'rejected')),
  answered_by uuid,
  answered_at timestamptz,
  reason text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (status = 'waiting' or (answered_by is not null and answered_at is not null)),
  check (status <> 'rejected' or reason is not null)
);
create table settlement ( -- Ownership: A month closed for an owner
  id uuid primary key default gen_random_uuid(),
  agreement_id uuid not null,
  period date not null,
  status text not null check (status in ('open', 'prepared', 'returned', 'published')),
  total_due numeric(14,2) not null check (total_due >= 0),
  prepared_by uuid,
  published_by uuid,
  published_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (agreement_id, period)
);
create table settlement_line ( -- Ownership: One line of a settlement and its source
  id uuid primary key default gen_random_uuid(),
  settlement_id uuid not null,
  kind text not null check (kind in ('rent', 'fee', 'maintenance', 'deduction', 'share', 'correction')),
  amount numeric(14,2) not null,
  source text not null,
  work_order_id uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table security_deposit ( -- Financial view: A deposit held for a unit
  id uuid primary key default gen_random_uuid(),
  contract_id uuid not null,
  amount numeric(14,2) not null check (amount >= 0),
  received_on date,
  due_back_on date not null,
  status text not null check (status in ('waiting', 'held', 'returned', 'partly_returned')),
  returned_amount numeric(14,2) check (returned_amount >= 0),
  books_id text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table handover_report ( -- Operations: Move-in or move-out report
  id uuid primary key default gen_random_uuid(),
  contract_id uuid not null,
  kind text not null check (kind in ('move_in', 'move_out')),
  done_on date not null,
  meter_readings jsonb not null,
  keys_count integer,
  tenant_signed_at timestamptz,
  company_signed_at timestamptz,
  owner_file_id uuid,
  full_file_id uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table handover_photo ( -- Operations: A photo inside a handover report
  id uuid primary key default gen_random_uuid(),
  report_id uuid not null,
  file_id uuid not null,
  note text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table work_order ( -- Operations: A repair or inspection
  id uuid primary key default gen_random_uuid(),
  code text not null unique,
  unit_id uuid,
  building_id uuid not null,
  type text not null,
  details text not null,
  priority text not null check (priority in ('high', 'normal')),
  work_stopped boolean not null,
  status text not null check (status in ('new', 'assigned', 'in_progress', 'waiting_tenant', 'closed')),
  due_at timestamptz,
  supplier_id uuid,
  assigned_to uuid,
  cost numeric(14,2) check (cost >= 0),
  paid_by text check (paid_by in ('owner', 'tenant', 'business_square', 'shared_revenue')),
  owner_approval_id uuid,
  rating smallint,
  reported_by uuid,
  first_reply_at timestamptz,
  closed_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (rating between 1 and 5)
);
create table supplier ( -- Operations: A supplier company
  id uuid primary key default gen_random_uuid(),
  name text not null,
  service text not null check (service in ('cleaning', 'security', 'maintenance', 'it')),
  phone text,
  agreed_response_hours integer not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table supplier_contract ( -- Operations: A contract with a supplier
  id uuid primary key default gen_random_uuid(),
  supplier_id uuid not null,
  building_id uuid,
  starts_on date not null,
  ends_on date not null,
  file_id uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table room ( -- Operations: A meeting room
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null,
  name text not null,
  capacity integer not null,
  hourly_price numeric(14,2) not null check (hourly_price >= 0),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table booking ( -- Operations: A room booking. Two can never overlap
  id uuid primary key default gen_random_uuid(),
  room_id uuid not null,
  tenant_company_id uuid not null,
  booked_by uuid not null,
  starts_at timestamptz not null,
  ends_at timestamptz not null,
  price numeric(14,2) not null check (price >= 0),
  status text not null check (status in ('booked', 'cancelled')),
  cancelled_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (ends_at > starts_at)
);
create table hospitality_item ( -- Operations: An item and how each building offers it
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null,
  name_ar text not null,
  name_en text not null,
  mode text not null check (mode in ('included', 'charged', 'not_offered')),
  price numeric(14,2) check (price >= 0),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table buffet_order ( -- Operations: An order from the buffet
  id uuid primary key default gen_random_uuid(),
  tenant_company_id uuid not null,
  ordered_by uuid not null,
  deliver_to text not null,
  status text not null check (status in ('received', 'delivered', 'cancelled')),
  total numeric(14,2) not null check (total >= 0),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table buffet_order_line ( -- Operations: One item of an order
  id uuid primary key default gen_random_uuid(),
  order_id uuid not null,
  item_id uuid not null,
  quantity integer not null,
  price numeric(14,2) not null check (price >= 0),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table visitor ( -- Operations: A visitor registered in advance
  id uuid primary key default gen_random_uuid(),
  tenant_company_id uuid not null,
  building_id uuid not null,
  name text not null,
  phone text not null,
  expected_at timestamptz not null,
  pass_type text not null check (pass_type in ('qr', 'message')),
  pass_code text not null unique,
  status text not null check (status in ('expected', 'arrived', 'cancelled')),
  arrived_at timestamptz,
  registered_by uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table access_request ( -- Operations: Cards, parking and after-hours requests
  id uuid primary key default gen_random_uuid(),
  tenant_company_id uuid not null,
  kind text not null check (kind in ('new_card', 'replace_card', 'cancel_card', 'visitor_parking', 'after_hours_access', 'after_hours_ac')),
  details text not null,
  for_date date,
  status text not null check (status in ('received', 'in_progress', 'done', 'not_possible')),
  requested_by uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table concierge_request ( -- Operations: A request to the concierge
  id uuid primary key default gen_random_uuid(),
  tenant_company_id uuid not null,
  building_id uuid not null,
  details text not null,
  status text not null check (status in ('received', 'in_progress', 'done', 'not_possible')),
  requested_by uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table contract_request ( -- Leasing: Renewal, other size or another location
  id uuid primary key default gen_random_uuid(),
  contract_id uuid not null,
  kind text not null check (kind in ('renewal', 'larger', 'smaller', 'move')),
  building_id uuid,
  notes text,
  status text not null check (status in ('received', 'in_progress', 'answered')),
  requested_by uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table building_info ( -- Content: Hours, rules, emergency numbers and Wi-Fi of a building
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null unique,
  opening_hours jsonb not null,
  rules_ar text,
  rules_en text,
  emergency_numbers jsonb not null,
  wifi_network text,
  wifi_secret_ref text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table announcement ( -- Content: A message to the tenants of a building
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null,
  text_ar text not null,
  text_en text not null,
  visible_from timestamptz not null,
  visible_until timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table invoice_copy ( -- Financial view: An invoice read from Zoho Books
  id uuid primary key default gen_random_uuid(),
  books_id text not null unique,
  tenant_company_id uuid not null,
  number text not null,
  issued_on date not null,
  due_on date not null,
  amount numeric(14,2) not null check (amount >= 0),
  balance numeric(14,2) not null check (balance >= 0),
  status text not null,
  pdf_file_id uuid,
  e_invoice_ref text,
  read_at timestamptz not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table payment_copy ( -- Financial view: A payment or receipt read from Zoho Books
  id uuid primary key default gen_random_uuid(),
  books_id text not null unique,
  invoice_id uuid,
  paid_on date not null,
  amount numeric(14,2) not null check (amount >= 0),
  receipt_file_id uuid,
  read_at timestamptz not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table tenant_permission ( -- Access: What a person in a tenant company may do
  id uuid primary key default gen_random_uuid(),
  user_id uuid not null unique,
  is_admin boolean not null,
  can_book boolean not null,
  can_order boolean not null,
  can_request boolean not null,
  can_see_invoices boolean not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  check (not is_admin or (can_book and can_order and can_request and can_see_invoices))
);

-- Phase 3
create table building_prospect ( -- Portfolio: A building under negotiation
  id uuid primary key default gen_random_uuid(),
  name text not null,
  city text,
  area_m2 numeric(12,2),
  stage text not null check (stage in ('first_contact', 'site_visit', 'offer_sent', 'signature', 'won', 'lost')),
  proposed_type text check (proposed_type in ('management', 'lease', 'revenue_sharing', 'fill')),
  next_step text,
  next_step_on date,
  responsible_id uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table fit_out_project ( -- Portfolio: Preparing a unit or building
  id uuid primary key default gen_random_uuid(),
  unit_id uuid,
  building_id uuid not null,
  contractor text not null,
  budget numeric(14,2) not null check (budget >= 0),
  planned_finish date not null,
  status text not null check (status in ('design', 'permits', 'works', 'handover', 'closed')),
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table fit_out_cost ( -- Portfolio: An actual cost of a project
  id uuid primary key default gen_random_uuid(),
  project_id uuid not null,
  amount numeric(14,2) not null check (amount >= 0),
  spent_on date not null,
  note text,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table fit_out_step ( -- Portfolio: A step in the timeline
  id uuid primary key default gen_random_uuid(),
  project_id uuid not null,
  name text not null,
  planned_on date not null,
  done_on date,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table parcel ( -- Operations: Mail or a parcel at reception
  id uuid primary key default gen_random_uuid(),
  tenant_company_id uuid not null,
  building_id uuid not null,
  arrived_at timestamptz not null,
  collected_at timestamptz,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table checklist_item ( -- Operations: A step of moving in or out
  id uuid primary key default gen_random_uuid(),
  contract_id uuid not null,
  kind text not null check (kind in ('move_in', 'move_out')),
  text_ar text not null,
  text_en text not null,
  done_at timestamptz,
  done_by uuid,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table survey ( -- Content: A short survey
  id uuid primary key default gen_random_uuid(),
  building_id uuid,
  question_ar text not null,
  question_en text not null,
  closes_on date not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table survey_answer ( -- Content: One answer
  id uuid primary key default gen_random_uuid(),
  survey_id uuid not null,
  user_id uuid not null,
  answer text not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (survey_id, user_id)
);
create table community_event ( -- Content: An event for tenants
  id uuid primary key default gen_random_uuid(),
  building_id uuid not null,
  title_ar text not null,
  title_en text not null,
  starts_at timestamptz not null,
  places integer,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);
create table event_place ( -- Content: A saved place
  id uuid primary key default gen_random_uuid(),
  event_id uuid not null,
  user_id uuid not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1,
  unique (event_id, user_id)
);
create table tenant_offer ( -- Content: An approved offer for tenants
  id uuid primary key default gen_random_uuid(),
  title_ar text not null,
  title_en text not null,
  valid_until date,
  is_approved boolean not null,
  created_at timestamptz not null default now(),
  row_version integer not null default 1
);

-- Links between tables
alter table building_service add foreign key (building_id) references building (id);
create index on building_service (building_id);
alter table floor add foreign key (building_id) references building (id);
create index on floor (building_id);
alter table unit add foreign key (floor_id) references floor (id);
create index on unit (floor_id);
alter table unit_photo add foreign key (unit_id) references unit (id);
create index on unit_photo (unit_id);
alter table unit_photo add foreign key (building_id) references building (id);
create index on unit_photo (building_id);
alter table unit_photo add foreign key (file_id) references file (id);
create index on unit_photo (file_id);
alter table price_range add foreign key (unit_id) references unit (id);
create index on price_range (unit_id);
alter table price_range add foreign key (changed_by) references app_user (id);
create index on price_range (changed_by);
alter table listing_request add foreign key (unit_id) references unit (id);
create index on listing_request (unit_id);
alter table listing_request add foreign key (owner_id) references owner (id);
create index on listing_request (owner_id);
alter table lead add foreign key (unit_id) references unit (id);
create index on lead (unit_id);
alter table lead add foreign key (building_id) references building (id);
create index on lead (building_id);
alter table lead add foreign key (broker_id) references broker (id);
create index on lead (broker_id);
alter table lead add foreign key (campaign_id) references campaign (id);
create index on lead (campaign_id);
alter table lead add foreign key (assigned_to) references app_user (id);
create index on lead (assigned_to);
alter table campaign_cost add foreign key (campaign_id) references campaign (id);
create index on campaign_cost (campaign_id);
alter table campaign_cost add foreign key (entered_by) references app_user (id);
create index on campaign_cost (entered_by);
alter table viewing add foreign key (lead_id) references lead (id);
create index on viewing (lead_id);
alter table viewing add foreign key (unit_id) references unit (id);
create index on viewing (unit_id);
alter table viewing add foreign key (employee_id) references app_user (id);
create index on viewing (employee_id);
alter table offer add foreign key (lead_id) references lead (id);
create index on offer (lead_id);
alter table offer add foreign key (unit_id) references unit (id);
create index on offer (unit_id);
alter table offer add foreign key (submitted_by) references app_user (id);
create index on offer (submitted_by);
alter table offer add foreign key (decided_by) references app_user (id);
create index on offer (decided_by);
alter table reservation add foreign key (unit_id) references unit (id);
create index on reservation (unit_id);
alter table reservation add foreign key (offer_id) references offer (id);
create index on reservation (offer_id);
alter table customer_contract add foreign key (offer_id) references offer (id);
create index on customer_contract (offer_id);
alter table customer_contract add foreign key (tenant_company_id) references tenant_company (id);
create index on customer_contract (tenant_company_id);
alter table customer_contract add foreign key (unit_id) references unit (id);
create index on customer_contract (unit_id);
alter table customer_contract add foreign key (use_type_id) references tax_rate (id);
create index on customer_contract (use_type_id);
alter table customer_contract add foreign key (signed_file_id) references file (id);
create index on customer_contract (signed_file_id);
alter table commission add foreign key (customer_contract_id) references customer_contract (id);
create index on commission (customer_contract_id);
alter table commission add foreign key (fill_contract_id) references fill_contract (id);
create index on commission (fill_contract_id);
alter table commission add foreign key (broker_id) references broker (id);
create index on commission (broker_id);
alter table commission add foreign key (employee_id) references app_user (id);
create index on commission (employee_id);
alter table commission add foreign key (owner_id) references owner (id);
create index on commission (owner_id);
alter table client_registration add foreign key (lead_id) references lead (id);
create index on client_registration (lead_id);
alter table client_registration add foreign key (unit_id) references unit (id);
create index on client_registration (unit_id);
alter table client_registration add foreign key (registered_by) references app_user (id);
create index on client_registration (registered_by);
alter table internal_approval add foreign key (offer_id) references offer (id);
create index on internal_approval (offer_id);
alter table internal_approval add foreign key (contract_id) references customer_contract (id);
create index on internal_approval (contract_id);
alter table internal_approval add foreign key (requested_by) references app_user (id);
create index on internal_approval (requested_by);
alter table internal_approval add foreign key (decided_by) references app_user (id);
create index on internal_approval (decided_by);
alter table owner_agreement add foreign key (owner_id) references owner (id);
create index on owner_agreement (owner_id);
alter table owner_agreement add foreign key (building_id) references building (id);
create index on owner_agreement (building_id);
alter table owner_agreement add foreign key (signed_file_id) references file (id);
create index on owner_agreement (signed_file_id);
alter table commission_rule add foreign key (agreement_id) references owner_agreement (id);
create index on commission_rule (agreement_id);
alter table fill_contract add foreign key (registration_id) references client_registration (id);
create index on fill_contract (registration_id);
alter table fill_contract add foreign key (agreement_id) references owner_agreement (id);
create index on fill_contract (agreement_id);
alter table fill_contract add foreign key (unit_id) references unit (id);
create index on fill_contract (unit_id);
alter table fill_contract add foreign key (signed_file_id) references file (id);
create index on fill_contract (signed_file_id);
alter table fill_contract add foreign key (uploaded_by) references app_user (id);
create index on fill_contract (uploaded_by);
alter table fill_contract add foreign key (rule_id) references commission_rule (id);
create index on fill_contract (rule_id);
alter table fill_offer add foreign key (registration_id) references client_registration (id);
create index on fill_offer (registration_id);
alter table fill_offer add foreign key (offer_id) references offer (id);
create index on fill_offer (offer_id);
alter table fill_offer add foreign key (answered_by) references app_user (id);
create index on fill_offer (answered_by);
alter table price_change_request add foreign key (unit_id) references unit (id);
create index on price_change_request (unit_id);
alter table price_change_request add foreign key (decided_by) references app_user (id);
create index on price_change_request (decided_by);
alter table owner_approval add foreign key (agreement_id) references owner_agreement (id);
create index on owner_approval (agreement_id);
alter table owner_approval add foreign key (unit_id) references unit (id);
create index on owner_approval (unit_id);
alter table owner_approval add foreign key (answered_by) references app_user (id);
create index on owner_approval (answered_by);
alter table settlement add foreign key (agreement_id) references owner_agreement (id);
create index on settlement (agreement_id);
alter table settlement add foreign key (prepared_by) references app_user (id);
create index on settlement (prepared_by);
alter table settlement add foreign key (published_by) references app_user (id);
create index on settlement (published_by);
alter table settlement_line add foreign key (settlement_id) references settlement (id);
create index on settlement_line (settlement_id);
alter table settlement_line add foreign key (work_order_id) references work_order (id);
create index on settlement_line (work_order_id);
alter table security_deposit add foreign key (contract_id) references customer_contract (id);
create index on security_deposit (contract_id);
alter table handover_report add foreign key (contract_id) references customer_contract (id);
create index on handover_report (contract_id);
alter table handover_report add foreign key (owner_file_id) references file (id);
create index on handover_report (owner_file_id);
alter table handover_report add foreign key (full_file_id) references file (id);
create index on handover_report (full_file_id);
alter table handover_photo add foreign key (report_id) references handover_report (id);
create index on handover_photo (report_id);
alter table handover_photo add foreign key (file_id) references file (id);
create index on handover_photo (file_id);
alter table work_order add foreign key (unit_id) references unit (id);
create index on work_order (unit_id);
alter table work_order add foreign key (building_id) references building (id);
create index on work_order (building_id);
alter table work_order add foreign key (supplier_id) references supplier (id);
create index on work_order (supplier_id);
alter table work_order add foreign key (assigned_to) references app_user (id);
create index on work_order (assigned_to);
alter table work_order add foreign key (owner_approval_id) references owner_approval (id);
create index on work_order (owner_approval_id);
alter table work_order add foreign key (reported_by) references app_user (id);
create index on work_order (reported_by);
alter table supplier_contract add foreign key (supplier_id) references supplier (id);
create index on supplier_contract (supplier_id);
alter table supplier_contract add foreign key (building_id) references building (id);
create index on supplier_contract (building_id);
alter table supplier_contract add foreign key (file_id) references file (id);
create index on supplier_contract (file_id);
alter table room add foreign key (building_id) references building (id);
create index on room (building_id);
alter table booking add foreign key (room_id) references room (id);
create index on booking (room_id);
alter table booking add foreign key (tenant_company_id) references tenant_company (id);
create index on booking (tenant_company_id);
alter table booking add foreign key (booked_by) references app_user (id);
create index on booking (booked_by);
alter table hospitality_item add foreign key (building_id) references building (id);
create index on hospitality_item (building_id);
alter table buffet_order add foreign key (tenant_company_id) references tenant_company (id);
create index on buffet_order (tenant_company_id);
alter table buffet_order add foreign key (ordered_by) references app_user (id);
create index on buffet_order (ordered_by);
alter table buffet_order_line add foreign key (order_id) references buffet_order (id);
create index on buffet_order_line (order_id);
alter table buffet_order_line add foreign key (item_id) references hospitality_item (id);
create index on buffet_order_line (item_id);
alter table visitor add foreign key (tenant_company_id) references tenant_company (id);
create index on visitor (tenant_company_id);
alter table visitor add foreign key (building_id) references building (id);
create index on visitor (building_id);
alter table visitor add foreign key (registered_by) references app_user (id);
create index on visitor (registered_by);
alter table access_request add foreign key (tenant_company_id) references tenant_company (id);
create index on access_request (tenant_company_id);
alter table access_request add foreign key (requested_by) references app_user (id);
create index on access_request (requested_by);
alter table concierge_request add foreign key (tenant_company_id) references tenant_company (id);
create index on concierge_request (tenant_company_id);
alter table concierge_request add foreign key (building_id) references building (id);
create index on concierge_request (building_id);
alter table concierge_request add foreign key (requested_by) references app_user (id);
create index on concierge_request (requested_by);
alter table contract_request add foreign key (contract_id) references customer_contract (id);
create index on contract_request (contract_id);
alter table contract_request add foreign key (building_id) references building (id);
create index on contract_request (building_id);
alter table contract_request add foreign key (requested_by) references app_user (id);
create index on contract_request (requested_by);
alter table building_info add foreign key (building_id) references building (id);
create index on building_info (building_id);
alter table announcement add foreign key (building_id) references building (id);
create index on announcement (building_id);
alter table site_proof add foreign key (file_id) references file (id);
create index on site_proof (file_id);
alter table site_proof add foreign key (approved_by) references app_user (id);
create index on site_proof (approved_by);
alter table invoice_copy add foreign key (tenant_company_id) references tenant_company (id);
create index on invoice_copy (tenant_company_id);
alter table invoice_copy add foreign key (pdf_file_id) references file (id);
create index on invoice_copy (pdf_file_id);
alter table payment_copy add foreign key (invoice_id) references invoice_copy (id);
create index on payment_copy (invoice_id);
alter table payment_copy add foreign key (receipt_file_id) references file (id);
create index on payment_copy (receipt_file_id);
alter table billing_request add foreign key (contract_id) references customer_contract (id);
create index on billing_request (contract_id);
alter table app_user add foreign key (owner_id) references owner (id);
create index on app_user (owner_id);
alter table app_user add foreign key (tenant_company_id) references tenant_company (id);
create index on app_user (tenant_company_id);
alter table user_role add foreign key (user_id) references app_user (id);
create index on user_role (user_id);
alter table user_role add foreign key (building_id) references building (id);
create index on user_role (building_id);
alter table tenant_permission add foreign key (user_id) references app_user (id);
create index on tenant_permission (user_id);
alter table audit_entry add foreign key (user_id) references app_user (id);
create index on audit_entry (user_id);
alter table file add foreign key (uploaded_by) references app_user (id);
create index on file (uploaded_by);
alter table whatsapp_number add foreign key (building_id) references building (id);
create index on whatsapp_number (building_id);
alter table conversation add foreign key (number_id) references whatsapp_number (id);
create index on conversation (number_id);
alter table conversation add foreign key (lead_id) references lead (id);
create index on conversation (lead_id);
alter table conversation add foreign key (handled_by) references app_user (id);
create index on conversation (handled_by);
alter table conversation_message add foreign key (conversation_id) references conversation (id);
create index on conversation_message (conversation_id);
alter table unit_event add foreign key (unit_id) references unit (id);
create index on unit_event (unit_id);
alter table building_prospect add foreign key (responsible_id) references app_user (id);
create index on building_prospect (responsible_id);
alter table fit_out_project add foreign key (unit_id) references unit (id);
create index on fit_out_project (unit_id);
alter table fit_out_project add foreign key (building_id) references building (id);
create index on fit_out_project (building_id);
alter table fit_out_cost add foreign key (project_id) references fit_out_project (id);
create index on fit_out_cost (project_id);
alter table fit_out_step add foreign key (project_id) references fit_out_project (id);
create index on fit_out_step (project_id);
alter table parcel add foreign key (tenant_company_id) references tenant_company (id);
create index on parcel (tenant_company_id);
alter table parcel add foreign key (building_id) references building (id);
create index on parcel (building_id);
alter table checklist_item add foreign key (contract_id) references customer_contract (id);
create index on checklist_item (contract_id);
alter table checklist_item add foreign key (done_by) references app_user (id);
create index on checklist_item (done_by);
alter table survey add foreign key (building_id) references building (id);
create index on survey (building_id);
alter table survey_answer add foreign key (survey_id) references survey (id);
create index on survey_answer (survey_id);
alter table survey_answer add foreign key (user_id) references app_user (id);
create index on survey_answer (user_id);
alter table community_event add foreign key (building_id) references building (id);
create index on community_event (building_id);
alter table event_place add foreign key (event_id) references community_event (id);
create index on event_place (event_id);
alter table event_place add foreign key (user_id) references app_user (id);
create index on event_place (user_id);

-- A room cannot be booked twice, and a unit cannot have two contracts on the same day
alter table booking add exclude using gist (room_id with =, tstzrange(starts_at, ends_at) with &&) where (status = 'booked');
alter table customer_contract add exclude using gist (unit_id with =, daterange(starts_on, ends_on, '[]') with &&) where (status in ('approved', 'signed', 'active'));

-- The managed badge and services never belong to a Fill building. Records that must not change are protected
create function no_badge_on_fill() returns trigger language plpgsql as $$
begin
  if exists (select 1 from owner_agreement g join building b on b.id = g.building_id
             where g.type = 'fill' and current_date between g.starts_on and g.ends_on
               and (b.is_managed or exists (select 1 from building_service s where s.building_id = b.id and s.is_on))) then
    raise exception 'A Fill building cannot have the managed badge or services';
  end if;
  return null;
end $$;
create trigger badge_building after insert or update on building for each statement execute function no_badge_on_fill();
create trigger badge_service after insert or update on building_service for each statement execute function no_badge_on_fill();
create trigger badge_agreement after insert or update on owner_agreement for each statement execute function no_badge_on_fill();

create function keep_record() returns trigger language plpgsql as $$
begin raise exception 'This record cannot be changed'; end $$;
create trigger keep_registration before update or delete on client_registration for each row execute function keep_record();
create trigger keep_owner_answer before update or delete on owner_approval for each row when (old.status <> 'waiting') execute function keep_record();
create trigger keep_audit before update or delete on audit_entry for each row execute function keep_record();
