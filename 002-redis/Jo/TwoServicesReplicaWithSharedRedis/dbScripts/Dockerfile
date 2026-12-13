FROM mcr.microsoft.com/mssql/server:2022-latest
WORKDIR /scripts
COPY createScripts.sql .

ENV ACCEPT_EULA=Y
ENV SA_PASSWORD=123

RUN /opt/mssql/bin/sqlservr & \
    sleep 30 && \
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -C -i /scripts/createScripts.sql && \
    /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "$SA_PASSWORD" -C -Q "SHUTDOWN"