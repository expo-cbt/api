# Vertical Slice Architecture (VSA)

> Organize modules by feature, not by type (technical layer). Each feature has everything it needs (route, controller, validation, service, repository, model) in one folder.

#### Advantages

- A change touches one folder, so PRs are smaller and merge conflicts are rarer.
- New devs can find everything for a feature in one place.
- Fits CQRS naturally, because reads and writes are separate slices.
- You can delete a feature by deleting its folder.
- Each slice is easy to test in isolation, end to end.
- It's a clean path to microservices, since slices group into bounded contexts.

## Model-View-Controller (MVC) Folder Structure

```sh
src/
├── models/                      # Data + business logic + DB access
│   ├── order.model.ts
│   ├── order-item.model.ts
│   └── user.model.ts
│
├── views/                       # Presentation (server-rendered templates)
│   ├── layouts/
│   │   └── main.ejs
│   ├── partials/
│   │   ├── header.ejs
│   │   └── footer.ejs
│   └── orders/
│       ├── index.ejs            # list orders
│       ├── show.ejs             # single order
│       └── new.ejs              # create form
│
├── controllers/                 # Handles request, calls model, picks view
│   ├── orders.controller.ts
│   └── users.controller.ts
│
├── routes/                      # URL -> controller mapping
│   ├── index.ts
│   ├── orders.routes.ts
│   └── users.routes.ts
│
├── middlewares/
│   ├── auth.middleware.ts
│   └── error-handler.middleware.ts
│
├── config/
│   ├── database.ts
│   └── env.ts
│
├── public/                      # Static assets
│   ├── css/
│   ├── js/
│   └── images/
│
└── app.ts
```

## Feature-based Folder Structure

```sh
MyApp/
│
├── Features/
│   │
│   ├── Users/
│   │   ├── UsersController.cs
│   │   ├── UserService.cs
│   │   ├── IUserService.cs
│   │   ├── UserRepository.cs
│   │   ├── IUserRepository.cs
│   │   ├── User.cs
│   │   └── DTOs/
│   │       ├── CreateUserRequest.cs
│   │       ├── UpdateUserRequest.cs
│   │       └── UserResponse.cs
│   │
│   ├── Products/
│   │   ├── ProductsController.cs
│   │   ├── ProductService.cs
│   │   ├── IProductService.cs
│   │   ├── ProductRepository.cs
│   │   ├── IProductRepository.cs
│   │   ├── Product.cs
│   │   └── DTOs/
│   │
│   └── Orders/
│       ├── OrdersController.cs
│       ├── OrderService.cs
│       ├── IOrderService.cs
│       ├── OrderRepository.cs
│       ├── IOrderRepository.cs
│       ├── Order.cs
│       └── DTOs/
│
├── Shared/
│   ├── DTOs/
│   ├── Exceptions/
│   └── Extensions/
│   ├── Middleware/
│   ├── Responses/
│
├── Data/
│   ├── AppDbContext.cs
│   └── Migrations/
│
├── appsettings.json
├── Program.cs
└── MyApp.csproj
```

## Command Query Responsibility Segregation (CQRS) + Vertical Slice

```sh
src/
├── main.ts
├── app.module.ts
│
├── features/
│   └── orders/
│       ├── orders.module.ts
│       │
│       ├── commands/                          # WRITE side
│       │   ├── create-order/
│       │   │   ├── create-order.endpoint.ts       # POST /orders
│       │   │   ├── create-order.command.ts
│       │   │   ├── create-order.handler.ts
│       │   │   ├── create-order.dto.ts
│       │   │   ├── create-order.validator.ts
│       │   │   └── create-order.handler.spec.ts
│       │   ├── cancel-order/
│       │   │   └── ...
│       │   └── index.ts                           # export CommandHandlers = [...]
│       │
│       ├── queries/                           # READ side
│       │   ├── get-order-by-id/
│       │   │   ├── get-order-by-id.endpoint.ts    # GET /orders/:id
│       │   │   ├── get-order-by-id.query.ts
│       │   │   ├── get-order-by-id.handler.ts
│       │   │   ├── order-details.view.ts          # read DTO shaped for the UI
│       │   │   └── get-order-by-id.handler.spec.ts
│       │   ├── list-user-orders/
│       │   │   └── ...
│       │   └── index.ts                           # export QueryHandlers = [...]
│       │
│       ├── events/                            # domain events + reactions
│       │   ├── order-created.event.ts
│       │   ├── order-cancelled.event.ts
│       │   ├── handlers/
│       │   │   ├── send-confirmation-email.handler.ts
│       │   │   └── update-order-summary-projection.handler.ts
│       │   └── index.ts
│       │
│       ├── sagas/                             # long-running workflows (optional)
│       │   └── order-fulfillment.saga.ts
│       │
│       ├── domain/                            # write model and invariants
│       │   ├── order.aggregate.ts
│       │   ├── order-item.entity.ts
│       │   └── order-status.enum.ts
│       │
│       └── read-models/                       # denormalized projections (optional)
│           └── order-summary.projection.ts
│
└── shared/
    ├── database/
    │   ├── write-db.service.ts                    # primary (Postgres)
    │   └── read-db.service.ts                     # replica / Redis / Elastic
    ├── messaging/
    │   └── event-publisher.ts                     # SNS/SQS, Kafka, outbox
    ├── behaviors/                                 # cross-cutting pipeline
    │   ├── logging.interceptor.ts
    │   ├── validation.pipe.ts
    │   └── transaction.interceptor.ts
    └── auth/
  main.ts
```

## Clean Architecture Folder Structure

```sh
src/
├── domain/                          # Core business rules. Zero framework deps.
│   ├── entities/
│   │   ├── order.entity.ts
│   │   └── order-item.entity.ts
│   ├── value-objects/
│   │   ├── money.vo.ts
│   │   └── order-status.vo.ts
│   ├── repositories/                # Interfaces only (ports)
│   │   └── order.repository.ts
│   ├── events/
│   │   └── order-created.event.ts
│   └── exceptions/
│       └── insufficient-stock.exception.ts
│
├── application/                     # Use cases. Orchestrates domain. Depends on domain only.
│   ├── use-cases/
│   │   ├── create-order/
│   │   │   ├── create-order.use-case.ts
│   │   │   ├── create-order.input.ts
│   │   │   └── create-order.output.ts
│   │   └── get-order-by-id/
│   │       └── get-order-by-id.use-case.ts
│   ├── ports/                       # Interfaces for external services
│   │   ├── payment-gateway.port.ts
│   │   └── event-publisher.port.ts
│   └── mappers/
│       └── order.mapper.ts
│
├── infrastructure/                  # Implements ports. DB, queues, 3rd-party APIs.
│   ├── persistence/
│   │   ├── prisma/
│   │   │   └── prisma.service.ts
│   │   ├── models/                  # ORM models (not domain entities)
│   │   │   └── order.model.ts
│   │   └── repositories/
│   │       └── prisma-order.repository.ts   # implements OrderRepository
│   ├── payment/
│   │   └── stripe-payment.gateway.ts        # implements PaymentGatewayPort
│   ├── messaging/
│   │   └── sqs-event.publisher.ts
│   └── config/
│       └── env.config.ts
│
├── presentation/                    # Delivery mechanism. HTTP, GraphQL, CLI, workers.
│   ├── http/
│   │   ├── controllers/
│   │   │   └── orders.controller.ts
│   │   ├── dtos/
│   │   │   ├── create-order.request.dto.ts
│   │   │   └── order.response.dto.ts
│   │   ├── guards/
│   │   └── filters/
│   │       └── domain-exception.filter.ts
│   └── consumers/
│       └── order-events.consumer.ts
│
├── modules/                         # NestJS DI wiring (binds interfaces to implementations)
│   └── orders.module.ts
│
└── main.ts
```
