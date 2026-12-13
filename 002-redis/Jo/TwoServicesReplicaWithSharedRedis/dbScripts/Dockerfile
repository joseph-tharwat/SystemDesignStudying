FROM mcr.microsoft.com/mssql/server:2022-latest
WORKDIR /scripts
COPY createScripts.sql .

ENV ACCEPT_EULA=Y
ENV MSSQL_SA_PASSWORD=YourStrong!Passw0rd

RUN /opt/mssql/bin/sqlservr & \
    sleep 30 && \
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /scripts/createScripts.sql && \
        (/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -Q "SHUTDOWN" || true)