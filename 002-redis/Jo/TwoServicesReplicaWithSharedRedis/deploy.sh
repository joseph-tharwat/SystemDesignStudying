#!/bin/bash

set -e;

set -a;
source .env;
set +a;

#check if docker swarm was init or not
if [ "$(docker info --format '{{.Swarm.LocalNodeState}}')" != "active" ]; then
    docker swarm init || docker swarm init --advertise-addr 127.0.0.1
fi

docker compose build 

docker stack deploy -c docker-compose.yml products
