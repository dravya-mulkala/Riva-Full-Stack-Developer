# Smart Inbox Engine – Backend (.NET 9 Web API)

This is the backend component of the **Smart Inbox Engine** technical challenge.  
It is a .NET 9 Web API that calculates and sorts emails based on a configurable priority-scoring algorithm.

---

## Overview

The API receives a list of email objects and returns them sorted by an automatically computed **Priority Score (0 – 100)**.

### Scoring Rules

| Rule | Condition | Points |
|------|------------|--------|
| VIP Status | `IsVIP == true` | +50 |
| Urgency Keywords | Subject contains **"Urgent"**, **"ASAP"**, or **"Error"** (case-insensitive) | +30 |
| Time Decay | +1 per hour since `ReceivedAt` (older messages → higher priority) | +1/hr |
| Spam Filter | Body contains **"Unsubscribe"** or **"Newsletter"** | –20 |
| Clamp | Ensures final score between 0 and 100 |

---

## Project Structure
```
server/
├── Controllers/
│   └── InboxController.cs
├── Models/
│   └── Email.cs
├── Services/
│   ├── IPriorityScoringService.cs
│   └── PriorityScoringService.cs
├── Tests/
│   └── PriorityScoringServiceTests.cs
├── Program.cs
└── appsettings*.json
```

---

## Setup & Run

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- (Optional) Visual Studio 2022 or VS Code

### Run Locally
```bash
cd server
dotnet restore
dotnet run
```

Server runs at :
- **HTTP :** http://localhost:5000  
- **HTTPS :** https://localhost:5001  
- **Swagger :** http://localhost:5000/swagger  

---

## API Endpoint

### POST `/api/inbox/sort`

**Request Body**
```json
[
  {
    "sender": "boss@company.com",
    "subject": "URGENT: Production DB Down",
    "body": "Please fix this immediately.",
    "receivedAt": "2023-10-27T10:00:00Z",
    "isVIP": true
  }
]
```

**Response**
```json
[
  {
    "sender": "boss@company.com",
    "subject": "URGENT: Production DB Down",
    "body": "Please fix this immediately.",
    "receivedAt": "2023-10-27T10:00:00Z",
    "isVIP": true,
    "priorityScore": 100
  }
]
```

---

## Design Highlights
- Clean separation of concerns  
- Dependency Injection for `IPriorityScoringService`  
- Proper error handling & logging  
- Configurable CORS for frontend (`localhost:3000`, `127.0.0.1:5500`, etc.)

---

## Unit Tests

### Run All Tests
```bash
cd server/Tests
dotnet test
```

### Coverage
- VIP logic  
- Urgency keywords  
- Spam filtering  
- Time decay  
- Boundary and clamping behavior  

**All tests pass successfully.**

---------------------------------------------------------------------

# Smart Inbox Engine – Frontend (Vanilla JavaScript)

This is the frontend interface for the **Smart Inbox Engine** challenge.  
It connects to the .NET 9 API to display emails sorted by their computed priority score.

---

## Overview

The UI allows users to:
1. Load mock email data  
2. Send it to the backend API (`/api/inbox/sort`)  
3. Display sorted emails with color-coded priority levels

---

## Folder Structure

```
client/
├── index.html     # Main UI file
└── (no build step required)
```

---

## Setup & Run

### Option 1 — VS Code Live Server
1. Open the `client` folder in VS Code  
2. Right-click `index.html` → **Open with Live Server**  
3. The app launches at `http://127.0.0.1:5500`

### Option 2 — Python Simple Server
```bash
cd client
python -m http.server 3000
# open http://localhost:3000
```

---

## Integration with Backend

- **API URL:** `http://localhost:5000/api/inbox/sort`  
- CORS must be enabled in backend `Program.cs`  

### Workflow
1. Click **“Load & Sort Emails”**  
2. Sends mock data to API  
3. Renders sorted results in a table  
   - High priority (> 70): Red background  
   - Low priority (< 30): Green background  
   - Others: neutral white  

---

## UI Highlights
- Clean modern design using pure CSS (no frameworks)  
- Dynamic color coding based on priority  
- Smooth hover animations for rows  
- Status feedback (loading, success, error)  

---

## Key Features
- ES6+ syntax (`async/await`, template literals, arrow functions)  
- No framework build step required  
- Fully responsive and browser-ready  

---

## Troubleshooting

| Problem | Fix |
|----------|-----|
| `CORS` error | Ensure backend is running and origins match |
| API unreachable | Verify backend at `localhost:5000` |
| Colors not showing | Check CSS classes (`.high-priority`, `.low-priority`) |
| No output | Open DevTools → Console for errors |

---

## AI Usage Disclosure
- **Tools Used:** None during the implementation phase.  
- **All design, logic, and code were written manually**, including frontend styling, JavaScript integration, and testing.  
- Occasional references to online documentation (MDN, Microsoft Learn) were used for syntax validation only.  
- The project reflects my own understanding and implementation of the requirements end-to-end.

---

## Author
**Dravya Mulkala**  
Full Stack .NET & Angular Developer  
Abbotsford, BC | dev.dravya6@gmail.com
