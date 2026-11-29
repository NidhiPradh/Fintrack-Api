-- FinTrack schema (PostgreSQL) - run in pgAdmin Query Tool on database: fintrackdb

CREATE TABLE users (
    user_id        SERIAL PRIMARY KEY,
    full_name      TEXT NOT NULL,
    email          TEXT NOT NULL,
    password_hash  TEXT NOT NULL,
    created_at     TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    is_active      BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE UNIQUE INDEX uq_users_email ON users (LOWER(email));

CREATE TABLE accounts (
    account_id       SERIAL PRIMARY KEY,
    user_id          INTEGER NOT NULL REFERENCES users(user_id),
    account_name     TEXT NOT NULL,
    account_type     TEXT NOT NULL CHECK (account_type IN ('Bank','Cash','Wallet')),
    opening_balance  NUMERIC(18,2) NOT NULL DEFAULT 0 CHECK (opening_balance >= 0),
    currency_code    CHAR(3) NOT NULL DEFAULT 'INR',
    created_at       TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    is_active        BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE categories (
    category_id    SERIAL PRIMARY KEY,
    user_id        INTEGER NULL REFERENCES users(user_id),   -- NULL = shared default
    category_name  TEXT NOT NULL,
    category_type  TEXT NOT NULL CHECK (category_type IN ('Income','Expense')),
    is_active      BOOLEAN NOT NULL DEFAULT TRUE
);
CREATE UNIQUE INDEX uq_categories_owner_name_type
    ON categories (COALESCE(user_id, 0), LOWER(category_name), category_type);

CREATE TABLE transactions (
    transaction_id    SERIAL PRIMARY KEY,
    user_id           INTEGER NOT NULL REFERENCES users(user_id),
    account_id        INTEGER NOT NULL REFERENCES accounts(account_id),
    category_id       INTEGER NOT NULL REFERENCES categories(category_id),
    amount            NUMERIC(18,2) NOT NULL CHECK (amount > 0),
    transaction_type  TEXT NOT NULL CHECK (transaction_type IN ('Income','Expense')),
    description       TEXT NULL,
    transaction_date  TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    created_at        TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC')
);

CREATE TABLE transfers (
    transfer_id      SERIAL PRIMARY KEY,
    user_id          INTEGER NOT NULL REFERENCES users(user_id),
    from_account_id  INTEGER NOT NULL REFERENCES accounts(account_id),
    to_account_id    INTEGER NOT NULL REFERENCES accounts(account_id),
    amount           NUMERIC(18,2) NOT NULL CHECK (amount > 0),
    transfer_date    TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    description      TEXT NULL,
    CONSTRAINT chk_transfer_different_accounts CHECK (from_account_id <> to_account_id)
);

CREATE TABLE budgets (
    budget_id      SERIAL PRIMARY KEY,
    user_id        INTEGER NOT NULL REFERENCES users(user_id),
    category_id    INTEGER NOT NULL REFERENCES categories(category_id),
    budget_month   DATE NOT NULL,
    budget_amount  NUMERIC(18,2) NOT NULL CHECK (budget_amount > 0),
    CONSTRAINT chk_budget_first_of_month CHECK (budget_month = DATE_TRUNC('month', budget_month)::DATE),
    CONSTRAINT uq_budget_user_category_month UNIQUE (user_id, category_id, budget_month)
);

CREATE TABLE savings_goals (
    goal_id         SERIAL PRIMARY KEY,
    user_id         INTEGER NOT NULL REFERENCES users(user_id),
    goal_name       TEXT NOT NULL,
    target_amount   NUMERIC(18,2) NOT NULL CHECK (target_amount > 0),
    current_amount  NUMERIC(18,2) NOT NULL DEFAULT 0 CHECK (current_amount >= 0),
    target_date     DATE NULL,
    status          TEXT NOT NULL DEFAULT 'Active' CHECK (status IN ('Active','Completed','Cancelled')),
    CONSTRAINT chk_goal_current_le_target CHECK (current_amount <= target_amount)
);

CREATE TABLE recurring_transactions (
    recurring_id      SERIAL PRIMARY KEY,
    user_id           INTEGER NOT NULL REFERENCES users(user_id),
    account_id        INTEGER NOT NULL REFERENCES accounts(account_id),
    category_id       INTEGER NOT NULL REFERENCES categories(category_id),
    amount            NUMERIC(18,2) NOT NULL CHECK (amount > 0),
    transaction_type  TEXT NOT NULL CHECK (transaction_type IN ('Income','Expense')),
    frequency         TEXT NOT NULL CHECK (frequency IN ('Weekly','Monthly','Yearly')),
    next_due_date     DATE NOT NULL,
    is_active         BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE refresh_tokens (
    refresh_token_id  SERIAL PRIMARY KEY,
    user_id           INTEGER NOT NULL REFERENCES users(user_id) ON DELETE CASCADE,
    token_hash        TEXT NOT NULL,
    expires_at        TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    created_at        TIMESTAMP WITHOUT TIME ZONE NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    revoked_at        TIMESTAMP WITHOUT TIME ZONE NULL
);

-- Indexes
CREATE INDEX ix_accounts_user            ON accounts (user_id);
CREATE INDEX ix_categories_user          ON categories (user_id);
CREATE INDEX ix_transactions_user_date   ON transactions (user_id, transaction_date DESC);
CREATE INDEX ix_transactions_account     ON transactions (account_id);
CREATE INDEX ix_transactions_category    ON transactions (category_id, transaction_type, transaction_date);
CREATE INDEX ix_transfers_user_date      ON transfers (user_id, transfer_date DESC);
CREATE INDEX ix_transfers_from           ON transfers (from_account_id);
CREATE INDEX ix_transfers_to             ON transfers (to_account_id);
CREATE INDEX ix_budgets_user_month       ON budgets (user_id, budget_month);
CREATE INDEX ix_goals_user_status        ON savings_goals (user_id, status);
CREATE INDEX ix_recurring_due            ON recurring_transactions (next_due_date) WHERE is_active;
CREATE UNIQUE INDEX uq_refresh_token_hash ON refresh_tokens (token_hash);
CREATE INDEX ix_refresh_user             ON refresh_tokens (user_id);

-- Default (shared) categories
INSERT INTO categories (user_id, category_name, category_type) VALUES
 (NULL,'Salary','Income'), (NULL,'Freelancing','Income'), (NULL,'Interest','Income'), (NULL,'Business Income','Income'),
 (NULL,'Food','Expense'), (NULL,'Rent','Expense'), (NULL,'Shopping','Expense'), (NULL,'Travel','Expense'),
 (NULL,'Electricity','Expense'), (NULL,'Medical','Expense');
