# COPILOT_LOG.md

# GitHub Copilot Usage Log

## Project
Delhivery Shipment Intelligence Platform (DSIP)

---

## Entry 1

### What I was working on
Creating the ShipmentRepository Book() method using ADO.NET.

### Copilot Suggestion
Suggested creating a SqlCommand with parameterized INSERT query using AddWithValue().

### Decision
**ACCEPTED**

### Reason
The suggestion used parameterized queries, preventing SQL Injection and reducing manual coding.

---

## Entry 2

### What I was working on
Creating the GetByAWB() repository method.

### Copilot Suggestion
Suggested using SqlDataReader to map database columns directly to the Shipment model.

### Decision
**ACCEPTED**

### Reason
The generated code was clean, readable, and correctly mapped all properties.

---

## Entry 3

### What I was working on
Developing the jQuery AJAX function for updating shipment status.

### Copilot Suggestion
Suggested sending the selected status directly using JSON.stringify(status).

### Decision
**MODIFIED**

### Reason
The generated code worked, but I added loading indicators, success/error notifications, and refreshed both the shipment table and statistics after updating the status.

---

## Entry 4

### What I was working on
Creating the Python End-of-Day Analytics Report.

### Copilot Suggestion
Suggested calculating average shipment weight using Python's sum() function.

### Decision
**ACCEPTED**

### Reason
The suggestion simplified the code and produced accurate calculations.

---

## Entry 5

### What I was working on
Implementing shipment status validation in the Repository layer.

### Copilot Suggestion
Suggested storing the valid statuses in the SQL database and validating against the database every time.

### Decision
**REJECTED**

### Reason
For this assessment, using a fixed string array in the repository was simpler, faster, and met all project requirements without introducing unnecessary database queries.

---

## Summary

| Entry | Decision |
|--------|----------|
| Repository Book Method | Accepted |
| GetByAWB Method | Accepted |
| AJAX Status Update | Modified |
| Python Analytics | Accepted |
| Status Validation | Rejected |