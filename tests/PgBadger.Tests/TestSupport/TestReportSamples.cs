namespace PgBadger.Tests.TestSupport;

internal static class TestReportSamples
{
    public const string ValidReportJson = """
        {
          "logs_type": {
            "postgres": {
              "ERROR": 3,
              "LOG": 7
            }
          },
          "log_files": ["postgresql.log"],
          "overall_stat": {
            "nlines": {
              "postgres": 42
            },
            "postgres": {
              "queries_number": 2,
              "errors_number": 3,
              "first_log_ts": "2026-04-21 02:21:02",
              "last_log_ts": "2026-04-21 02:26:15",
              "first_query_ts": "2026-04-21 02:21:04",
              "last_query_ts": "2026-04-21 02:23:56",
              "queries_duration": {
                "execute": 3000.5
              }
            }
          },
          "connection_info": {
            "postgres": {
              "count": 4
            }
          },
          "session_info": {
            "postgres": {
              "count": 2
            }
          },
          "error_info": {
            "postgres": {
              "ERROR: relation does not exist": {
                "count": 3,
                "date": ["2026-04-21 02:22:41", "2026-04-21 02:23:04"],
                "error": [
                  "ERROR: relation tests does not exist",
                  "ERROR: relation tests does not exist",
                  "ERROR: relation tests does not exist",
                  "ERROR: fourth sample should be omitted"
                ],
                "statement": ["select * from tests;"],
                "db": ["app", "app"],
                "user": ["postgres"],
                "app": ["psql"]
              }
            }
          },
          "top_slowest": {
            "postgres": [
              ["2000.5", "2026-04-21 02:21:04", "select pg_sleep(2);", "app", "postgres", "[local]", "psql", null, null, "query-1"],
              ["1000", "2026-04-21 02:23:56", "select pg_sleep(1);", "app", "postgres", "[local]", "psql", null, null, null]
            ]
          }
        }
        """;

    public const string OptimizedReportJson = """
        {
          "logs_type": {
            "postgres": {
              "ERROR": 1,
              "LOG": 5
            }
          },
          "overall_stat": {
            "nlines": {
              "postgres": 30
            },
            "postgres": {
              "queries_number": 4,
              "errors_number": 1,
              "first_log_ts": "2026-04-21 03:00:00",
              "last_log_ts": "2026-04-21 03:10:00",
              "queries_duration": {
                "execute": 2000
              }
            }
          },
          "connection_info": {
            "postgres": {
              "count": 2
            }
          },
          "session_info": {
            "postgres": {
              "count": 1
            }
          },
          "error_info": {
            "postgres": {
              "ERROR: timeout": {
                "count": 1,
                "error": ["ERROR: timeout while executing query"]
              }
            }
          },
          "top_slowest": {
            "postgres": [
              ["700", "2026-04-21 03:01:00", "select 1;", "app", "postgres", "[local]", "psql", null, null, null]
            ]
          }
        }
        """;

    public const string InvalidJson = "{ invalid json";
}
