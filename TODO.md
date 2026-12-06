# TODO

## Human review: Gmail SMTP setup

Before running the app, a human must configure the Gmail account used to send messages:

1. Enable 2-Step Verification on the Google account.
2. Create a Google App Password for this application. Use the App Password, not the account's regular password. App Passwords may be unavailable for some Google Workspace accounts or accounts with certain security policies.
3. Set `GMAIL_ADDRESS` to the sender Gmail address and `GMAIL_APP_PASSWORD` to the App Password in the environment of the machine running the app. Remove spaces from the App Password if Google displays it in groups. Do not put credentials in `config.json` or commit them to source control.
4. Add each recipient's email address to that resident's configuration.

The app connects to `smtp.gmail.com` using TLS on port 587. The configured Gmail account is the sender; use a dedicated account for regular sending, and account for Google's sending limits. Because delivery is automatic, review the resident recipient addresses and Gmail setup before running the app.
