import sys
import pandas as pd
from sklearn.tree import DecisionTreeRegressor
from datetime import datetime

data = {
    "date": [
        "2026-05-01", "2026-05-02", "2026-05-03", "2026-05-04",
        "2026-05-05", "2026-05-06", "2026-05-07", "2026-05-08",
        "2026-05-09", "2026-05-10", "2026-05-11", "2026-05-12",
        "2026-05-13", "2026-05-14", "2026-05-15", "2026-05-16",
        "2026-05-17", "2026-05-18", "2026-05-19", "2026-05-20"
    ],
    "croissants_needed": [
        45, 82, 90, 40,
        42, 44, 46, 50,
        85, 95, 43, 41,
        47, 49, 52, 88,
        96, 42, 45, 48

    ]




}




df = pd.DataFrame(data)

df["date"] = pd.to_datetime(df["date"])
df["day_of_week"] = df["date"].dt.dayofweek

df["day"] = df["date"].dt.day
df["month"] = df["date"].dt.month

X = df[["day_of_week", "day", "month"]]
y = df["croissants_needed"]

model = DecisionTreeRegressor(random_state=42)



model.fit(X, y)





input_date = sys.argv[1]


date = datetime.strptime(input_date, "%Y-%m-%d")

day_of_week = date.weekday()


day = date.day


month = date.month

input_data = pd.DataFrame({
    "day_of_week": [day_of_week],
    "day": [day],
    "month": [month]
})

prediction = model.predict(input_data)

print(round(prediction[0]))