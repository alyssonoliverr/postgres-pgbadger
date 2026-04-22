FROM perl:5.36

RUN apt-get update && apt-get install -y \
    git \
    build-essential \
    libjson-xs-perl \
    && rm -rf /var/lib/apt/lists/*

RUN cpan install Text::CSV JSON::XS

RUN git clone https://github.com/darold/pgbadger.git /pgbadger

WORKDIR /pgbadger

ENTRYPOINT ["perl", "pgbadger"]