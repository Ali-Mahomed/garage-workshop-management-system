# Assignment Notes

## Problem Statement
The task is to build a desktop application for a garage workshop that can manage customer records, repair jobs, and spare parts while also requiring secure user login and clean navigation across multiple forms.

## Real-World Context
Small and medium workshops often track service work manually. This system demonstrates a digital alternative where the receptionist or manager can keep customer details, monitor work progress, and control spare-part stock levels.

## Form Summary
- **LoginForm**: Validates user credentials before granting access.
- **DashboardForm**: Central menu for navigating to customer, job, and inventory modules.
- **CustomerForm**: Handles customer and vehicle CRUD operations and validation.
- **InventoryForm**: Handles parts CRUD operations, stock validation, and restocking.
- **JobForm**: Creates and tracks repair jobs, calculates totals, and marks jobs complete.

## Course Concepts Applied
- **Variables**: Used across forms for IDs, names, costs, quantities, and status values.
- **Validation**: User input checks run before add/update actions.
- **Exception Handling**: `try-catch` blocks around parsing, list operations, and file operations.
- **Decision Structures**: `if/else` for validation and logic branching, `switch` for status/navigation behavior.
- **Loops**: `for` loops for field clearing and indexed operations, `foreach` loops for list processing.
- **Methods**: Reusable methods such as `ValidateCustomerInput`, `CalculateJobTotal`, and `UpdatePartStock`.
- **Multiple Forms**: Proper form transitions and user workflow across system modules.
