FROM mcr.microsoft.com/mssql/server:2022-latest
WORKDIR /scripts
COPY createScripts.sql .

ARG DB_PASS
ENV ACCEPT_EULA=Y
ENV MSSQL_SA_PASSWORD=$DB_PASS

RUN /opt/mssql/bin/sqlservr & \
    sleep 30 && \
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -i /scripts/createScripts.sql && \
        (/opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$MSSQL_SA_PASSWORD" -C -Q "SHUTDOWN" || true)