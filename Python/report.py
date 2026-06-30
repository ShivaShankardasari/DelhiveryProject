import requests
import csv
import sys
from datetime import datetime

# ==========================================
# API Base URL
# ==========================================

API_BASE_URL = "https://localhost:7150/api/Shipment"

# ==========================================
# Get Shipments
# ==========================================

def get_shipments():
    response = requests.get(API_BASE_URL, verify=False)
    response.raise_for_status()
    return response.json()

# ==========================================
# Get Statistics
# ==========================================

def get_stats():
    response = requests.get(API_BASE_URL + "/stats", verify=False)
    response.raise_for_status()
    return response.json()

# ==========================================
# Export CSV
# ==========================================

def export_csv(shipments):

    filename = "delhivery_report_" + datetime.now().strftime("%Y%m%d") + ".csv"

    with open(filename, "w", newline="", encoding="utf-8") as file:

        writer = csv.writer(file)

        writer.writerow([
            "ShipmentId",
            "AWBNumber",
            "SenderName",
            "ReceiverName",
            "Origin",
            "Destination",
            "WeightKg",
            "Status",
            "BookedAt"
        ])

        for s in shipments:

            writer.writerow([
                s["shipmentId"],
                s["awbNumber"],
                s["senderName"],
                s["receiverName"],
                s["origin"],
                s["destination"],
                s["weightKg"],
                s["status"],
                s["bookedAt"]
            ])

    print(f"\nCSV Exported Successfully : {filename}")

# ==========================================
# Main
# ==========================================

def main():

    try:

        shipments = get_shipments()
        stats = get_stats()

    except requests.exceptions.RequestException:

        print("ERROR: DSIP API is offline.")

        sys.exit(1)

    total = len(shipments)

    if total > 0:

        average_weight = sum(s["weightKg"] for s in shipments) / total

        heaviest = max(shipments, key=lambda x: x["weightKg"])

    else:

        average_weight = 0

        heaviest = None

    print("=" * 50)
    print(" DELHIVERY — END OF DAY SHIPMENT REPORT")
    print(" Date :", datetime.now().strftime("%Y-%m-%d"))
    print("=" * 50)

    print(" Total Shipments :", total)
    print(" Booked :", stats["booked"])
    print(" In Transit :", stats["inTransit"])
    print(" Out for Delivery :", stats["outForDelivery"])
    print(" Delivered :", stats["delivered"])
    print(" RTO :", stats["rto"])

    print("-" * 50)

    print(" Avg Weight :", round(average_weight, 2), "kg")

    if heaviest:

        print(" Heaviest :", heaviest["awbNumber"],
              "(" + str(heaviest["weightKg"]) + " kg)")

    print("=" * 50)

    if "--export" in sys.argv:

        export_csv(shipments)


if __name__ == "__main__":
    main()