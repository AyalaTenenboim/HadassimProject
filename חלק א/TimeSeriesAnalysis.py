import pandas as pd

def preprocess_data(file_path):
    df = pd.read_csv(file_path)
    # df = pd.read.parquent(file_path)
    if df.isnull().values.any():
        print("הנתונים מכילים ערכים חסרים")
        df = df.dropna()

    df['timestamp'] = pd.to_datetime(df['timestamp'], dayfirst=True, errors='coerce')

    if df['timestamp'].isnull().any():
        print("יש חותמות זמן בפורמט לא חוקי")
        df = df.dropna(subset=['timestamp'])

    if df.duplicated().any():
        print("יש כפילויות בנתונים")
        df = df.drop_duplicates()

    df['value'] = pd.to_numeric(df['value'], errors='coerce')

    if df['value'].isnull().any():
        print("יש ערכים מספריים לא חוקיים")
        df = df.dropna(subset=['value'])

    return df

def compute_hourly_average(df):
    df['hour_start'] = df['timestamp'].dt.floor('h')
    result = df.groupby('hour_start')['value'].mean().reset_index()
    return result

file_path = "time_series.csv"
#file_path = "time_series.parquent"
df = preprocess_data(file_path)
hourly_avg = compute_hourly_average(df)

hourly_avg.to_csv("hourly_avg.csv", index=False)
print("חישוב הממוצעים הסתיים בהצלחה")