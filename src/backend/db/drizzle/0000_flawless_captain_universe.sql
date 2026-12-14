CREATE TABLE "users_table" (
	"userID" serial PRIMARY KEY NOT NULL,
	"username" text NOT NULL,
	"role" text DEFAULT 'visitor' NOT NULL,
	"email" text NOT NULL,
	"status" text DEFAULT 'active' NOT NULL,
	CONSTRAINT "users_table_username_unique" UNIQUE("username"),
	CONSTRAINT "users_table_email_unique" UNIQUE("email")
);
