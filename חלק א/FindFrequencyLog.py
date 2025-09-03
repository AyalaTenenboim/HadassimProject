# -*- coding: utf-8 -*-
import os
import collections
import heapq
import pandas as pd


def split_file(file_path, split_size=10 ** 6):
    index = 0
    split_files = []
    with open(file_path, 'r', encoding='utf-8', errors='replace') as file:
        while True:
            lines = file.readlines(split_size)
            if not lines:
                break
            split_file = f"split_log_file_{index}.txt"
            split_files.append(split_file)
            index += 1
            with open(split_file, 'w', encoding='utf-8') as pf:
                pf.writelines(lines)
    return split_files

def count_errors_in_file(file_path):
    error_counts = collections.Counter()
    with open(file_path, 'r', encoding='utf-8', errors='replace') as file:
        for line in file:
            error_code = extract_error_code(line)
            if error_code:
                error_counts[error_code] += 1
    return error_counts


def extract_error_code(line):
    parts = line.strip().split("Error: ")
    return parts[-1] if len(parts) > 1 else None


def merge_counts(split_files):
    total_counts = collections.Counter()
    for file in split_files:
        total_counts.update(count_errors_in_file(file))
    return total_counts


def get_top_n_errors(error_counts, n):
    return heapq.nlargest(n, error_counts.items(), key=lambda x: x[1])

def process_log_file(log_file, n):
    if log_file.endswith('.xlsx'):
        df = pd.read_excel(log_file, header=None)
        log_lines = df.iloc[:, 0].astype(str).tolist()
        with open("converted_logs.txt", "w", encoding='utf-8') as new_file:
            new_file.writelines("\n".join(log_lines) + "\n")
        log_file = "converted_logs.txt"

    split_files = split_file(log_file)

    merged_counts = merge_counts(split_files)

    top_errors = get_top_n_errors(merged_counts, n)

    print("Top N error codes:")
    for code, count in top_errors:
        print(f"{code}: {count}")


log_file ='logs.txt.xlsx'
FrequencyNumber = 5
process_log_file(log_file, FrequencyNumber)