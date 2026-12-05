# Data Pipeline

**Definition:** an automated series of steps that moves data from one or more **sources** to a **destination**, and usually cleans, transforms, or enriches it along the way.

**Simple analogy:** like a water pipeline. Raw water goes in, gets filtered and treated, and comes out ready to use.

## Core stages

1. **Ingest / Extract:** pull data from sources (databases, APIs, files, event streams, IoT devices).
2. **Transform / Process:** clean, validate, deduplicate, join, aggregate, or reformat it.
3. **Load / Store:** write it to a destination (data warehouse, data lake, another DB, cloud storage, a dashboard).
4. **Orchestrate and monitor:** schedule the runs, handle retries and failures, and track data quality.

## Types

- **Batch:** runs on a schedule or a trigger and processes chunks of data. Example: a nightly export of sales to a warehouse.
- **Streaming / real-time:** processes events continuously as they arrive. Example: fraud detection on payments.
- **ETL:** transform _before_ loading. This is the traditional on-prem approach.
- **ELT:** load raw data first, then transform it inside the warehouse. This is the modern cloud approach (Snowflake, BigQuery).
- **Reverse ETL:** push warehouse data back into business tools like a CRM.

## Common tools

- **Orchestration:** Airflow, Azure Data Factory, AWS Step Functions, Dagster, Prefect
- **Streaming:** Kafka, Azure Event Hubs, AWS Kinesis
- **Processing:** Spark / Databricks, dbt (transforms in SQL)
- **Destinations:** Snowflake, BigQuery, Redshift, Synapse / Fabric, S3, Blob Storage

## Key qualities of a good pipeline

- **Reliable:** retries, alerting, and no silent failures.
- **Idempotent:** re-running it doesn't create duplicates.
- **Scalable:** handles growth in data volume.
- **Observable:** logs, metrics, and lineage (where each piece of data came from).
- **Data quality checks:** schema validation, null checks, row counts.

## Example (using your CBT case)

- The admin click → extract exam records → serialize to JSON → upload to Firebase flow is a **small, on-demand batch pipeline**.

## Interview one-liner

> "A data pipeline is an automated flow that moves data from sources to a destination, usually extracting, transforming, and loading it along the way. It can be batch or streaming, and a good one is reliable, idempotent, observable, and has data quality checks built in."

# Why ELT Became the Modern Cloud Approach

**In short:** cloud warehouses made compute **cheap, elastic, and separate from storage**. So it now makes more sense to load the raw data first and transform it _inside_ the warehouse, instead of on a separate ETL server beforehand.

## Main reasons

**1. Storage and compute are separate**

- Snowflake and BigQuery store data cheaply in object storage, and compute scales on demand.
- Keeping raw data around costs almost nothing, and you only pay for compute while transforms are running.
- Old on-prem warehouses had fixed, expensive capacity, so you transformed data _before_ loading to save space.

**2. The warehouse is the most powerful engine you have**

- Massively parallel processing (MPP) handles transforms on billions of rows faster than a separate ETL server.
- There's no need to keep up a dedicated transformation cluster (Informatica, SSIS servers, and the like).

**3. You keep the raw data**

- With ETL, the raw data is gone after it's transformed. If the business logic changes, you have to re-extract from the source.
- With ELT, the raw data stays in the warehouse, so you can **re-run or change transforms any time** without touching the source systems.
- Supports auditing, debugging, and reprocessing history.

**4. Transforms are just SQL**

- Tools like **dbt** let analysts write transforms in SQL, with version control, tests, and docs.
- Analytics engineers can own the transforms, so not everything has to go through specialized ETL developers.
- Brings software practices to data work: Git, CI/CD, code review.

**5. Faster ingestion**

- Loading raw data is simple and quick, especially with managed connectors like **Fivetran, Airbyte, Azure Data Factory**.
- Data is available sooner, and transforms can catch up later.

**6. Handles semi-structured data**

- Snowflake (`VARIANT`) and BigQuery (`JSON`, nested types) can load raw JSON as-is and parse it with SQL later.
- No need to define every schema up front.

**7. Flexibility for different consumers**

- The same raw data can be transformed different ways for BI, finance, and ML, all without re-extracting.

## When ETL still makes sense

- **Sensitive data:** you need to mask or remove PII _before_ it lands anywhere (compliance requirements like GDPR or HIPAA).
- **Heavy non-SQL processing:** image processing, complex ML feature engineering, or real-time streaming transforms.
- **Cost control:** at very high volume, warehouse compute for transforms can get expensive.
- **Legacy or on-prem warehouses** with limited compute.

## Trade-offs of ELT

- **Compute costs can spike** if transforms are inefficient or run too often.
- **Raw data needs governance**, or the warehouse turns into a mess.
- **Security risk:** raw PII sits in the warehouse unless you mask it properly.

## Interview one-liner

> "ELT became standard because cloud warehouses separate cheap storage from elastic compute. It's cheaper and faster to load raw data first and transform it in place with SQL, usually with dbt. You keep the raw data for reprocessing, ingestion is simpler, and analysts can own the transforms. ETL still makes sense when you need to mask sensitive data before loading or do heavy non-SQL processing."
