ALTER TABLE "users_table" ALTER COLUMN "role" SET DEFAULT 'user';--> statement-breakpoint
ALTER TABLE "users_table" ADD COLUMN "password_hash" text NOT NULL;--> statement-breakpoint
ALTER TABLE "users_table" ADD COLUMN "createdAt" timestamp DEFAULT now();