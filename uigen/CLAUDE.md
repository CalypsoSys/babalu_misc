# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```bash
# Initial setup
npm run setup              # npm install + prisma generate + migrations

# Development
npm run dev                # Start dev server with Turbopack on port 3000

# Production
npm run build
npm run start

# Code quality
npm run lint               # ESLint

# Testing
npm run test               # Vitest (unit tests in src/lib/__tests__/)

# Database
npm run db:reset           # Reset SQLite database
```

All scripts require `NODE_OPTIONS='--require ./node-compat.cjs'` for compatibility — this is already included in the npm scripts.

To run a single test file: `npx vitest run src/lib/__tests__/<file>.test.ts`

## Environment

Use the local environment setup described in README.md. Set JWT_SECRET for authentication. ANTHROPIC_API_KEY is optional.

## Architecture

**UIGen** is a Next.js 15 app where users describe React components in natural language and the AI generates them with live preview.

### Core Data Flow

1. User types a prompt in `ChatInterface` → POST to `/api/chat`
2. `/api/chat/route.ts` calls `streamText()` (Vercel AI SDK) with two tools:
   - `str_replace_editor` — edits file contents via string replacement
   - `file_manager` — creates/renames/deletes files
3. Tool calls update a `VirtualFileSystem` (in-memory, no disk writes)
4. `FileSystemProvider` broadcasts VFS changes to all consumers
5. `PreviewFrame` transpiles JSX→JS with Babel standalone and renders in a sandboxed iframe

### Key Modules

| Module | Purpose |
|---|---|
| `src/lib/file-system.ts` | `VirtualFileSystem` class — in-memory file tree, serializes to JSON for DB storage |
| `src/lib/contexts/file-system-context.tsx` | React context wrapping VFS; provides file CRUD to all components |
| `src/lib/contexts/chat-context.tsx` | Chat message state and streaming logic |
| `src/lib/transform/jsx-transformer.ts` | Transpiles JSX, builds CDN import maps, generates preview HTML |
| `src/lib/provider.ts` | Returns `AnthropicProvider` or `MockLanguageModel` based on API key |
| `src/lib/tools/str-replace.ts` | AI tool: targeted string replacement in files |
| `src/lib/tools/file-manager.ts` | AI tool: file create/rename/delete |
| `src/lib/prompts/generation.tsx` | System prompt for AI code generation |
| `src/lib/auth.ts` | JWT session management (httpOnly cookies, 7-day expiry) |

### State Management

- No Redux/Zustand — uses React Context exclusively
- `FileSystemProvider` is the source of truth for file state
- `ChatProvider` manages message history and streaming state
- Anonymous users: work tracked in `localStorage` via `anon-work-tracker.ts`

### Data Persistence

- Prisma ORM with SQLite (`prisma/dev.db`)
- Two models: `User` (email + bcrypt password) and `Project`
- `Project.messages` and `Project.data` are JSON strings (serialized VFS)
- Auth uses server actions in `src/actions/index.ts`; project CRUD in other files under `src/actions/`

### Preview Sandboxing

`jsx-transformer.ts` generates a full HTML document with:
- An import map pointing React/ReactDOM to esm.sh CDN
- Babel standalone for in-browser JSX transpilation
- The component source inlined as a module script
- Rendered inside a sandboxed `<iframe>` in `PreviewFrame`

### Route Structure

- `/` — Home; redirects to existing project or creates new one
- `/[projectId]` — Project workspace (chat + editor + preview)
- `/api/chat` — Streaming AI generation endpoint
