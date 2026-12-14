
#!/bin/bash
# Tell Linux to execute this script using the Bash interpreter.


# The URL of your YARP gateway.
# All requests will go through YARP, not directly to the backend servers.
URL="http://localhost:5000/hello/hello"


# The total number of HTTP requests we want to send.
REQUESTS=500


# The maximum number of requests running concurrently.
# For example, 50 means we can have up to 50 requests executing at the same time.
CONCURRENCY=50


# Create a temporary file to store all HTTP responses.
# mktemp generates a unique temporary filename.
TEMP_FILE=$(mktemp)


# Display the test configuration.
echo "Sending $REQUESTS requests with concurrency $CONCURRENCY..."
echo ""


# seq 1 500 generates numbers from 1 to 500.
# Each number represents one HTTP request.
#
# The pipe (|) sends these numbers to xargs.
#
# xargs -P 50 runs up to 50 commands simultaneously.
# -I {} replaces {} with the current number.
#
# sh -c executes the following commands using a shell.
seq "$REQUESTS" | xargs -P "$CONCURRENCY" -I {} sh -c '

    # Send an HTTP GET request to YARP using curl.
    # -s disables the progress bar and unnecessary output.
    # --max-time 30 sets a maximum of 30 seconds per request.
    #
    # The response body is saved in the variable "response".
    response=$(curl -s --max-time 30 "'"$URL"'")

    # $? contains the exit code of the previous command (curl).
    # 0 means curl completed successfully.
    # A non-zero value means curl encountered an error.
    status=$?

    # Check whether the request succeeded.
    if [ $status -eq 0 ]; then

        # Print the HTTP response.
        # This could be something like "Hello from Server-A".
        echo "$response"

    else

        # Print FAILED if curl encountered an error.
        echo "FAILED"

    fi

# Append the result of each request to the temporary file.
' >> "$TEMP_FILE"


# Display a heading for the distribution results.
echo "=== Backend Distribution ==="


# sort:
# Sort all responses alphabetically.
#
# uniq -c:
# Count consecutive identical responses.
#
# sort -nr:
# Sort the counts numerically in descending order.
#
# This shows how many requests each backend handled,
# assuming each backend returns a unique response.
sort "$TEMP_FILE" | uniq -c | sort -nr


# Print an empty line for readability.
echo ""


# Display the total number of responses recorded.
echo "=== Total Requests ==="


# wc -l counts the number of lines in the temporary file.
wc -l < "$TEMP_FILE"


# Print an empty line.
echo ""


# Display the failed request count.
echo "=== Failed Requests ==="


# grep -c counts the lines containing exactly FAILED.
#
# || true prevents the script from treating zero failures
# as an error (grep returns exit code 1 when no matches exist).
grep -c '^FAILED$' "$TEMP_FILE" || true


# Delete the temporary file after finishing the test.
# This prevents unnecessary temporary files from accumulating.
rm "$TEMP_FILE"
