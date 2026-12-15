
#!/bin/bash

URL="http://localhost:5000/hello/hello"

REQUESTS_COUNT=500
CONCURANCY_COUNT=50

RESULT_FILE=$(mktemp)

echo "start load test for $REQUESTS_COUNT requests with $CONCURANCY_COUNT concurrency"
echo ""

seq $REQUESTS_COUNT | xargs -n 1 -P $CONCURANCY_COUNT sh -c '

    RESPONSE=$(curl -s $1)
    
    STATUS_CODE=$?

    if [ $STATUS_CODE -eq 0 ]; then
        echo $RESPONSE
    else
        echo "FAILED" 
    fi
     
' requestsLoop $URL >> $RESULT_FILE

echo "Result Summary: "
echo "------------------------------"
printf "%-15s | %-15s\n" "Requests count" "instance ID"
echo "------------------------------"
sort $RESULT_FILE | uniq -c | awk '{printf  "%-15s | %-15s\n", $1, $2}'
echo "------------------------------"


TOTAL_COUNT=$(wc -l < $RESULT_FILE)
FAILED_COUNT=$(grep -c "^FAILED" $RESULT_FILE||true)
SUCCESS_COUNT=$(($TOTAL_COUNT - $FAILED_COUNT))

echo "Total result count: $TOTAL_COUNT"
echo "Total succeeded count: $SUCCESS_COUNT"
echo "Total failed count: $FAILED_COUNT"

rm $RESULT_FILE
 
