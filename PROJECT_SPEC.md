# Project Specification: SARDIRIM RESTORAN (Sardirim Restaurant ERP & POS)

## 1. Project Overview & Context
This document serves as the absolute source of truth and system context for building the **Sardirim Restoran** enterprise system. The goal is to modernize a legacy restaurant management blueprint into a highly performant, distributed, and scalable system using a decoupled modern architecture.

### Technical Stack
- **Backend:** .NET 10 Web API (using Minimal APIs, Clean Architecture, and EF Core).
- **Frontend:** React + Vite (Typescript, Tailwind CSS, Zustand for State Management).
- **Real-Time Communication:** ASP.NET Core SignalR (for instant updates between waiters, kitchen, and cashier).
- **Database:** PostgreSQL or MS SQL Server (designed for strong transactional consistency).

---

## 2. Core Business Rules & Transactional Integrity
- **Stock Depletion Rule:** The exact moment a chef/cook *starts* preparing a meal (`In Progress` state), the system must automatically deduce the raw ingredients/materials from the inventory/stock according to the recipe recipe definition.
- **Unit of Work & Concurrency:** Multi-user environments (multiple waiters ordering simultaneously) require strict concurrency control (Optimistic/Pessimistic locking) to ensure inventory levels never drop below zero.
- **Cross-Branch Readiness:** The architecture must accommodate multi-branch setups via static IP networks.

---

## 3. Persona-Driven Technical Requirements (User Stories)

### Persona A: Ahmet Can - Waiter / Service Staff
* **Context:** Operating on mobile/tablet interfaces on the restaurant floor.
* **Requirements:**
  1. **Dynamic Table Layout:** Visual grid system representing dining rooms and tables. Tables must reflect real-time color-coded states: `Empty` (Green), `Occupied` (Red), `Bill Requested` (Yellow), `Dirty/Cleaning` (Orange).
  2. **Order Capture:** Ability to select a table, browse a categorized menu, select modifiers/options (e.g., "No onions", "Medium rare"), and instantly push the order to the kitchen.
  3. **Order Modification & Splits:** Ability to add items to an existing open table or request table transfers/merges.

### Persona B: Mehmet Alkan - Kitchen Chef / Head Cook
* **Context:** Operating on a static, high-visibility touch-screen monitor in a harsh kitchen environment.
* **Requirements:**
  1. **Real-time Order Queue:** A persistent dashboard display showing incoming orders sorted by timestamp and priority. No page refreshes allowed (SignalR driven).
  2. **State Management:** Items must transition seamlessly through: `Pending` -> `Preparing` (Triggers Stock Depletion) -> `Ready for Pickup`.
  3. **Audio-Visual Alerts:** Visual flashing or optional sound cues when a new order arrives or an order exceeds standard preparation thresholds.

### Persona C: Meltem Sancak - Reservation & Reception Desk
* **Context:** Desktop web interface managing client onboarding and booking schedules.
* **Requirements:**
  1. **Central Reservation Matrix:** A calendar/timeline view showing table availability across dates and hours.
  2. **Omnichannel Ingestion:** Manual entry for phone bookings alongside a public API surface allowing registered users to reserve tables via a self-service web portal.
  3. **Lifecycle Management:** Actions to cancel, postpone, or flag bookings as "No Show" or "Arrived".

### Persona D: Bekir Hakkıoğlu - Cashier / Till Operator
* **Context:** Secure desktop point-of-sale (POS) terminal processing financial transactions.
* **Requirements:**
  1. **Table Ledger View:** Ability to see exact ordered items and totals mapped by table numbers.
  2. **Billing Status Synchronization:** Real-time visibility when a waiter flags a table as "Bill Requested".
  3. **Transaction Closure:** Processing multi-payment methods (Cash, Credit Card, Split Bills) and marking the table state back to `Dirty` or `Empty`.

### Persona E: İsmail Taşdelen - Accounting & Finance Manager
* **Context:** Back-office accounting dashboard looking for strict bookkeeping compliance.
* **Requirements:**
  1. **Double-Entry Ledger Integrity:** Tracking cash registers (`Kasa`) and client/supplier current accounts (`Cari Hesap`).
  2. **Financial Vouchers:** Generation of Cash Vouchers (`Kasa Fişi`) and Journal Vouchers (`Cari Fiş`).
  3. **Reporting Engine:** Real-time generation of Account Statements (`Ekstre`) and Trial Balances (`Mizan`) adhering to standard accounting principles.

### Persona F: Hüseyin Camlıgöz - IT Infrastructure Director
* **Context:** DevOps, deployment, and operational maintenance.
* **Requirements:**
  1. **Lightweight Deployment:** Minimize runtime dependencies on premises. The app must run seamlessly on corporate intranets using static IPs and standard gateway routers.
  2. **Data Durability:** Automated database backup/restore operations accessible through a controlled administrative UI.
  3. **Audit Trail & RBAC:** Comprehensive security logging recording *Who did What and When* (Audit logging on all mutations). Strict Role-Based Access Control (Admin, Accountant, Cashier, Kitchen, Waiter).

---

## 4. Architectural Instructions for the Agent
When writing code or generating components for this project, you must adhere to the following:
1. **Clean Architecture Guidelines:** Separate domain models, application logic (CQRS pattern via MediatR is preferred), and infrastructure/web APIs in the backend.
2. **REST & SignalR Separation:** Use RESTful JSON endpoints for standard CRUD operations (Accounting, Reservations) and dedicated SignalR Hubs for the live operational workflow (Waiter -> Kitchen -> Cashier).
3. **State Management (Frontend):** Do not keep shared business states locally inside React components. Use a global Zustand store to handle active orders, active tables, and notification events.
4. **Validation:** Implement FluentValidation in the .NET layer to enforce constraints (e.g., preventing orders on non-existent tables or checkout with zero items).
## 5. Stakeholder Interviews (Original Requirements)

> **Note to Agent:** The following raw interview transcripts provide the "voice of the user" to guide UX/UI decisions and business logic nuances. These requirements represent the core operational needs of the Sardirim Restoran staff[cite: 1].

### I. Management & Vision (Bora Beken, Chairman)
*   **Target Market:** A high-end luxury restaurant chain operating in Istanbul and surrounding provinces[cite: 1].
*   **Core Objectives:** Full management of reservations, stock levels, accounting (debt/credit), and automated cost calculations[cite: 1].
*   **The "Kitchen" Logic:** "When a meal is made, the materials must be deducted from stock automatically. For example, 1 portion of kebab needs 250g of meat and 50g of onion"[cite: 1].
*   **Financial Tracking:** Implementation of accounting balances (debt/credit) with suppliers and automated customer billing processes[cite: 1].

### II. Front-of-House (Muammer Altın, Waiter)
*   **Operational Pain Points:** Delays in order processing and a critical lack of real-time status visibility[cite: 1].
*   **Specific Functional Needs:**
    *   The ability to check if a customer at a reserved table has already placed a pre-order via phone[cite: 1].
    *   Mobile order entry that instantly notifies the kitchen staff[cite: 1].
    *   Real-time notifications on mobile devices when the kitchen marks an order as "Ready for Pickup"[cite: 1].
    *   A live view of all table reservation statuses[cite: 1].

### III. Back-of-House (Cemil Altun, Chef)
*   **Workflow Integration:** Acknowledging incoming orders by interacting with a visual element (image/icon), which triggers a notification back to the waiter's device[cite: 1].
*   **Visibility:** Clear identification of which waiter sent which specific order[cite: 1].
*   **Inventory Automation:** "When I start processing, it should drop the ingredients from the inventory list"[cite: 1].

### IV. Administration & Finance (İsmail Taşdelen, Accounting & Bekir Hakkıoğlu, Cashier)
*   **Cashier Requirements:** A dashboard to identify tables that have requested their bills to ensure quick turnover[cite: 1].
*   **Accounting Requirements:** Standardized accounting logic including:
    *   Cash and Current account tracking[cite: 1].
    *   Processing of expense and income vouchers[cite: 1].
    *   Generation of Trial Balances (*Mizan*) and Account Statements (*Ekstre*)[cite: 1].

### V. Technical Constraints (Hüseyin Camlıgöz, IT Department)
*   **Legacy Infrastructure:** Branches utilize legacy Windows Server 2003 machines; the solution must be easy to deploy and low-maintenance[cite: 1].
*   **Connectivity:** Branches are linked via static IP ADSL connections[cite: 1].
*   **Security & Compliance:**
    *   Strict Role-Based Access Control (RBAC) is mandatory[cite: 1].
    *   Detailed audit logs (recording who performed what action and when) must be maintained[cite: 1].