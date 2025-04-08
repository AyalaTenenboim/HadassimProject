# import pandas as pd
#
# def preprocess_data(file_path):
#     df = pd.read_csv(file_path)
#
#     if df.isnull().values.any():
#         print("אזהרה: הנתונים מכילים ערכים חסרים")
#         df = df.dropna()
#
#     df['timestamp'] = pd.to_datetime(df['timestamp'], dayfirst=True, errors='coerce')
#
#     if df['timestamp'].isnull().any():
#         print("אזהרה: יש חותמות זמן בפורמט לא חוקי")
#         df = df.dropna(subset=['timestamp'])
#
#     if df.duplicated().any():
#         print("יש כפילויות בנתונים")
#         df = df.drop_duplicates()
#
#     df['value'] = pd.to_numeric(df['value'], errors='coerce')
#
#     if df['value'].isnull().any():
#         print("יש ערכים מספריים לא חוקיים")
#         df = df.dropna(subset=['value'])
#
#     return df
#
# def compute_hourly_average(df):
#     df['hour_start'] = df['timestamp'].dt.floor('h')
#     result = df.groupby('hour_start')['value'].mean().reset_index()
#     return result
#
# file_path = "time_series.csv"
# df = preprocess_data(file_path)
# hourly_avg = compute_hourly_average(df)
#
# hourly_avg.to_csv("hourly_avg.csv", index=False)
# print("חישוב הממוצעים הסתיים בהצלחה")

import pandas as pd

# קריאת הנתונים
df = pd.read_csv('time_series.csv')

# א. בדיקה של פורמט התאריך
df['timestamp'] = pd.to_datetime(df['timestamp'], errors='coerce', dayfirst=True)
invalid_dates = df[df['timestamp'].isnull()]  # חיפוש תאריכים לא תקינים
if not invalid_dates.empty:
    print(f"נתונים לא תקינים בתאריכים: \n{invalid_dates}")

# ב. בדיקה של כפילויות
duplicates = df[df.duplicated(subset=['timestamp'], keep=False)]
if not duplicates.empty:
    print(f"יש כפילויות בתאריכים: \n{duplicates}")

# ג. בדיקה נוספת: האם יש ערכים חסרים (NaN) בעמודת הערכים
missing_values = df[df['value'].isnull()]
if not missing_values.empty:
    print(f"יש ערכים חסרים: \n{missing_values}")