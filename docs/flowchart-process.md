# Flowchart Logic: Create Repair Job

## Step-by-Step Process
1. **Start**
2. Open **Job Tracking Form**
3. Enter job details:
   - Customer ID
   - Vehicle Registration
   - Job Description
   - Labour Cost
   - Parts Cost
   - Status
4. Validate all required fields and numeric values
5. **Valid?**
   - **No**: Show validation message and return to input step
   - **Yes**: Continue
6. Calculate total cost:
   - `TotalCost = LabourCost + PartsCost`
7. Save the repair job to in-memory list
8. Save updated job list to `jobs.csv`
9. Refresh jobs grid
10. Display success message
11. **End**
