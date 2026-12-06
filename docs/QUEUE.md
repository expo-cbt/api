# Queue

## Hangfire x SignalR

Use Hangfire's fire-and-forget job: your API endpoint enqueues the export and returns a job ID right away (like dispatching a Laravel queued job from a controller).

- **Trigger:** `BackgroundJob.Enqueue<ExportService>(x => x.RunAsync(request))` from the endpoint
- **Status:** return the job ID so the client can poll, or notify when done via webhook, email, or SignalR
- **Dependency:** Hangfire needs a storage backend, and `Hangfire.PostgreSql` can reuse your existing Postgres
- **Lighter alternative:** `Channel<T>` plus a `BackgroundService` for an in-app queue, but jobs are lost if the app restarts
- **Rest of the flow:** the same extract, transform, and Cloudinary raw upload as before, with the file name based on the job ID so retries stay idempotent

## BackgroundService x Azure Functions

Both work, and they win in different situations; Hangfire is just the lowest-effort fit for on-demand jobs inside an existing ASP.NET app.

- **`BackgroundService`:**
  - It has no persistence, so queued exports vanish if the app restarts or redeploys (like Laravel's `sync` queue driver)
  - You must build retries, job status, and a dashboard yourself
  - It is fine for small, low-stakes exports where losing a job is acceptable
- **Azure Functions:**
  - A queue-triggered function (Storage Queue or Service Bus) is a solid choice, like Laravel queues on SQS with Vapor
  - It adds separate deployment, infrastructure, and cost
  - Timeouts on the Consumption plan can cut off long exports, so you'd need the Premium plan or Durable Functions
  - It is best if you're already on Azure, want isolated scaling, or the export is heavy enough to hurt your API
