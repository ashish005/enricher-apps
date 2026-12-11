#!/bin/bash

# Check if a port number is provided
if [ -z "$1" ]; then
  echo "Usage: $0 <port_number>"
  exit 1
fi

PORT=$1

# Find the process ID (PID) using the port
PID=$(lsof -t -i :$PORT)

# Check if the PID is found
if [ -z "$PID" ]; then
  echo "No process found using port $PORT"
  exit 1
fi

# Kill the process using the found PID
echo "Killing process with PID $PID using port $PORT"
kill -9 $PID

# Check if the kill command was successful
if [ $? -eq 0 ]; then
  echo "Process using port $PORT has been killed."
else
  echo "Failed to kill the process."
fi

#./kill_port.sh 5002