.PHONY: run build test db-up db-down db-update dev

run:
	dotnet run --project src/MortgagePlatform.Api

build:
	dotnet build

test:
	dotnet test

verify: 
	dotnet clean 
	dotnet restore 
	dotnet build 
	dotnet test

db-up:
	docker compose up -d

db-down:
	docker compose down

db-update:
	dotnet ef database update \
		--project src/Modules/Mortgages/MortgagePlatform.Modules.Mortgages \
		--startup-project src/MortgagePlatform.Api \
		--context MortgagesDbContext

dev: db-up db-update
	dotnet run --project src/MortgagePlatform.Api

help:
	@echo "Available commands:"
	@echo "  make dev        Start dependencies, migrate DB and run API"
	@echo "  make run        Run API"
	@echo "  make build      Build solution"
	@echo "  make test       Run tests"
	@echo "  make db-up      Start PostgreSQL"
	@echo "  make db-down    Stop PostgreSQL"
	@echo "  make db-update  Apply EF Core migrations"