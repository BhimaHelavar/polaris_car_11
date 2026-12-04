# 0003 Local only; outside systems are improvement points
Status: accepted

Real email, Teams, Azure Blob, Google sign-in, App Insights and reminders are out of scope. Notifications are rows plus a log file. Each is noted as an improvement point in the LLD. Behind an interface (`IActivityRecorder` and future notifier) so swapping is local to one slice.
