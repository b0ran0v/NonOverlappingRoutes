# C#/.NET Functional Test - Delivery Route Optimization

This project contains a C#/.NET solution for the Delivery Route Optimization functional test. The goal is to implement a method that calculates the maximum number of non-overlapping delivery routes from a list of time intervals.

## Solution Overview

The implementation uses a **greedy algorithm**, which is a standard and efficient approach for solving the interval scheduling problem. The core idea is to sort all routes by their **end time** and iteratively select the next route that does not conflict with the previously selected one.

This approach guarantees an optimal solution because by always choosing the route that finishes earliest, we maximize the time remaining for subsequent routes.

## Setup and Execution Instructions

This project is built using .NET 8.

1.  **Clone the Repository**:
    ```bash
    git clone <repository-url>
    cd <repository-directory>
    ```

2.  **Restore Dependencies**:
    Open a terminal in the project's root directory and run:
    ```bash
    dotnet restore
    ```

3.  **Run the Project**:
    To execute the code and see the test harness output, run:
    ```bash
    dotnet run
    ```
    The program will print the results of several test cases to the console, verifying the correctness of the solution.

## Assumptions

1.  **Non-Overlapping Adjacency**: Routes that are adjacent are considered non-overlapping. For example, a route ending at time `6` and another starting at time `6` can both be selected.
2.  **Valid Intervals**: It is assumed that each route `(start, end)` in the input list is valid, meaning `start <= end`. The algorithm does validate only the start > end case.
3.  **Integer Time Units**: Start and end times are represented as integers.