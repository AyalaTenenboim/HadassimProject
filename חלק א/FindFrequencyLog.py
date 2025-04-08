import os
import collections
import heapq
import pandas as pd


def split_file(file_path, split_size=10 ** 6):
    index = 0
    split_files = []  # шщйод мазсеп щоеъ дчбцйн дофецмйн
    with open(file_path, 'r', encoding='utf-8', errors='replace') as file:
        while True:
            lines = file.readlines(split_size)
            if not lines:
                break
            split_file = f"split_log_file_{index}.txt"
            split_files.append(split_file)  # десфъ щн дчебх дофецм мшщйод
            index += 1
            with open(split_file, 'w', encoding='utf-8') as pf:
                pf.writelines(lines)
    return split_files  # озжйшйн аъ шщйоъ дчбцйн дофецмйн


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


# def process_log_file(log_file, n):
#     # бочшд щм чебх Excel
#     index = 0
#     if log_file.endswith('.xlsx'):
#         df = pd.read_excel(log_file)
#         log_lines = df.iloc[:, 0].astype(str).tolist()
#         with open("converted_logs.txt", "w", encoding='utf-8') as new_file:
#             new_file.writelines("\n".join(log_lines))
#         log_file = "converted_logs.txt"
#
#     # фйцем дчебх мзмчйн
#     split_files = split_file(log_file)
#
#     # зйбеш дсфйшеъ олм дзмчйн
#     merged_counts = merge_counts(split_files)
#
#     # чбмъ д-N дщвйаеъ дщлйзеъ бйеъш
#     top_errors = get_top_n_errors(merged_counts, n)
#
#     # дгфсъ дъецаеъ
#     print("Top N error codes:")
#     for code, count in top_errors:
#         print(f"{code}: {count}")


def process_log_file(log_file, n):
    # бочшд щм чебх Excel
    if log_file.endswith('.xlsx'):
        df = pd.read_excel(log_file)
        # ан йщ йеъш отоегд азъ, бзш аъ дтоегд дшащерд
        log_lines = df.iloc[:, 0].astype(str).tolist()
        # щоеш аъ лм дщешеъ бчебх ичси швйм
        with open("converted_logs.txt", "w", encoding='utf-8') as new_file:
            new_file.writelines("\n".join(log_lines) + "\n")  # десфъ че згщ бсеу лм щешд
        log_file = "converted_logs.txt"

    # фйцем дчебх мзмчйн
    split_files = split_file(log_file)

    # зйбеш дсфйшеъ олм дзмчйн
    merged_counts = merge_counts(split_files)

    # чбмъ д-N дщвйаеъ дщлйзеъ бйеъш
    top_errors = get_top_n_errors(merged_counts, n)

    # дгфсъ дъецаеъ
    print("Top N error codes:")
    for code, count in top_errors:
        print(f"{code}: {count}")


# чшйад мферчцйд
log_file = "logs.txt.xlsx"
FrequencyNumber = 5
process_log_file(log_file, FrequencyNumber)