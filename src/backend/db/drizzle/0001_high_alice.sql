ALTER TABLE "users_table" DROP CONSTRAINT "users_table_username_unique";--> statement-breakpoint
CREATE UNIQUE INDEX "users_username_lower_idx" ON "users_table" USING btree (lower("username"));