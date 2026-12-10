# Deployment

🔴 https://account.live.com/closeaccount

Use Azure App Service for both, like having two separate Laravel Forge sites on one server plan.

**.NET Web API**

- Create a resource: **Web App**, runtime stack **.NET 11**, Linux, pick a region and plan
- Open **Deployment Center**, choose **GitHub**, then select your repo and branch (it generates a GitHub Actions workflow)
- Push to the branch and wait for the workflow to finish
- Add secrets (connection strings, JWT keys) under **Environment variables**
- Browse `https://<app-name>.azurewebsites.net/api` to confirm Swagger loads

**Next.js app**

- Create another **Web App**, runtime stack **Node 22 LTS**, Linux, same resource group and plan to save cost
- Set `output: "standalone"` in `next.config.js`
- Open **Deployment Center**, choose **GitHub**, then select the repo and branch
- Set the **Startup Command** under Configuration to `node server.js`
- Add `NEXT_PUBLIC_API_URL` (your API URL) under **Environment variables**, then redeploy

**Connect them**

- Enable CORS on the API app (**CORS** blade) with your Next.js app URL as an allowed origin
- Keep HTTPS Only turned on for both

Alternatively, **Static Web Apps** is a cheaper, simpler option for the Next.js side, and it connects to GitHub the same way.


Use App Service **F1 (Free)** for the .NET API and Static Web Apps **Free** for Next.js, like two free-tier sites on Laravel Forge.

Azure signup still asks for a card for verification, but these two SKUs are not billed.

**.NET Web API (App Service F1)**

- Create a resource: **Web App**, runtime stack **.NET 11**, Linux
- Under **Pricing plan**, choose **Free F1**
- Open **Deployment Center**, choose **GitHub**, then select your repo and branch
- Push to the branch, wait for the workflow to finish, then open `https://<app-name>.azurewebsites.net/api`

**Next.js (Static Web Apps Free)**

- Create a resource: **Static Web App**, plan type **Free**
- Choose **GitHub**, then select your repo and branch
- Set **Build preset** to **Next.js** (or Custom with output location `out`)
- Set `output: "export"` in `next.config.js`, since a static export is the safest fit for the free plan
- Add `NEXT_PUBLIC_API_URL` as a build variable in your GitHub Actions workflow

**Connect them**

- Enable CORS on the API app with your Static Web App URL as an allowed origin

**Free-tier limits to expect**

- F1 has 1 GB RAM, shared compute at 60 min/day of CPU, no custom domain, and no always-on, so the API may be slow on the first request after idle
- The Free Static Web Apps plan allows 250 MB max per app and 100 GB bandwidth per month, and if you go over, the site can't be served
- Use SQLite or an external free database, since neither plan includes one


Yes, but it's free for 12 months only, not permanently. With an Azure free account, you can use Azure Database for PostgreSQL flexible server free for 12 months, with up to 750 hours of Burstable B1MS and 32 GB storage plus 32 GB backup storage per month.

- **Setup:** search for **Azure Database for PostgreSQL flexible server** in the portal, create it from your free account, and choose the **Burstable B1ms** tier with storage at or under 32 GB.
- **Billing watch:** the portal still shows an estimated monthly cost when you create it from a free account, which is normal if you stay within the free limits.
- **Storage trap:** the free meter counts provisioned storage, not used data, so going above 32 GB provisioned triggers an overage.
- **After 12 months:** it starts billing, so delete it when your tutorial is done.

If you want absolutely free beyond that, use SQLite (what your project already uses) or an external free-tier Postgres like Neon or Supabase.