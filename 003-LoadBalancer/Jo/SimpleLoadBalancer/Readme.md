# Simple Load Balancer with YARP

A simple load balancer built with [YARP], the same package used in the rate limiter project. Here it is used only for load balancing: the policy is chosen in the configuration, with no custom code.

```
Client ──► Gateway (YARP load balancer) ──┬─► hello instance 1
                                          ├─► hello instance 2
                                          └─► hello instance 3
```

## Projects

| Project | Role |
|---|---|
| `Gateway` | The load balancer. It receives requests and chooses which instance gets each one |
| `HelloService` | A simple endpoint. It runs as many instances, so the load balancing policy can be tested |

## Load balancing policy

The policy is set in `docker-compose.yml`, in the gateway's environment variables. Comment out all of them except the one you want to test:

```yaml
# - ReverseProxy__Clusters__hello-api__LoadBalancingPolicy=PowerOfTwoChoices
- ReverseProxy__Clusters__hello-api__LoadBalancingPolicy=RoundRobin
# - ReverseProxy__Clusters__hello-api__LoadBalancingPolicy=LeastRequests
# - ReverseProxy__Clusters__hello-api__LoadBalancingPolicy=Random
# - ReverseProxy__Clusters__hello-api__LoadBalancingPolicy=FirstAlphabetical
```

## Run with Docker Swarm

Use the deploy script:

```bash
bash deploy.sh
```

It initializes Swarm if needed, builds the images and deploys the stack. After changing the policy in `docker-compose.yml`, run the script again to apply it.

## Test the load balancer

Use the load test script:

```bash
bash LoadTest.sh
```

The script sends many requests and prints how many requests reached each instance.
You can change the requests count in the file if you want. 
