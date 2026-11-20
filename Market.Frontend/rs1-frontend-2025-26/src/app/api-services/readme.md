# API Services

## Šta su API servisi?

`api-services` sadrže **tanke servise** koji komuniciraju direktno sa backend API kontrolerima.

To su servisi:
* **1:1 sa backend kontrolerima** – jedan servis po kontroleru
* **bez poslovne logike** – samo HTTP pozivi
* **bez UI logike** – ne brinu se o forme, validacijama, notifikacijama
* **bez lokalnog state-a** – ne čuvaju podatke
* **bez transformacija** – vraćaju podatke onakve kakve backend vrati
* **samo poziv → DTO ulaz / DTO izlaz**

Ovo je **najniži FE sloj** koji priča s backendom.

---

## Arhitektura - Gdje ide šta?

```
Backend (C# Controllers)
         ↓
    API Servisi (1:1 mapping)
         ↓
    Komponente (direktno koriste API servise)
         ↓
    (opciono) Form Servisi (za reusable forme)
```

**Princip:** Komponente direktno koriste API servise. Ako ista forma postoji u više komponenti (npr. add + edit), izvlačimo je u **Form servis**.

---

## Struktura foldera

```
api-services/
├── auth/
│   ├── auth-api.model.ts
│   └── auth-api.service.ts
├── subjects/
│   ├── subjects-api.model.ts
│   └── subjects-api.service.ts
├── tutors/
│   ├── tutors-api.model.ts
│   └── tutors-api.service.ts
└── readme.md
```

Svaki folder predstavlja jedan backend kontroler.

---

## Konvencije imenovanja

### Folderi
```
kebab-case, jednina ili množina prema backend kontroleru
Primjer: subjects, tutors, auth
```

### Fajlovi
```
{entity}-api.model.ts    // DTOs i interfejsi
{entity}-api.service.ts  // HTTP servis
```

### Klase i interfejsi
```typescript
// REQUEST modeli (input za backend)
ListSubjectsRequest
CreateSubjectCommand
UpdateSubjectCommand

// RESPONSE modeli (output sa backenda)
ListSubjectsResponse
ListSubjectsQueryDto
GetSubjectByIdQueryDto

// SERVISI
SubjectsApiService
TutorsApiService
AuthApiService
```

---

## Anatomija API servisa

### 1. Model fajl (`*-api.model.ts`)

Sadrži **samo TypeScript tipove** – DTOs koji se koriste za komunikaciju s backendom.

```typescript
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

// REQUEST - šta šaljemo backendu
export class ListSubjectsRequest extends BasePagedQuery {
  name?: string | null;
  categoryId?: number | null;
  sortBy: string = 'Name';
  sortDir: string = 'asc';
}

// RESPONSE ITEM - jedan objekat iz liste
export interface ListSubjectsQueryDto {
  id: number;
  name: string;
  difficultyLevel: string;
  tutorCount: number;
}

// RESPONSE - šta dobijamo nazad
export type ListSubjectsResponse = PageResult<ListSubjectsQueryDto>;

// COMMAND - za CREATE/UPDATE
export interface CreateSubjectCommand {
  name: string;
  description?: string | null;
  difficultyLevel: string;
  categoryIds: number[];
}
```

**Pravila:**
- Koristimo tipove koji odgovaraju backend DTOs
- `Request` sufiks za query parametre
- `Response` sufiks za odgovore
- `Command` sufiks za create/update payloade
- Nullable property definišemo kao `property?: type | null`

---

### 2. Service fajl (`*-api.service.ts`)

Sadrži **samo HTTP pozive** prema backend kontroleru.

```typescript
import { inject, Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  CreateSubjectCommand,
  GetSubjectByIdQueryDto,
  ListSubjectsRequest,
  ListSubjectsResponse,
  UpdateSubjectCommand,
} from './subjects-api.model';
import { buildHttpParams } from '../../core/models/build-http-params';

@Injectable({
  providedIn: 'root',
})
export class SubjectsApiService {
  private readonly baseUrl = `${environment.apiUrl}/Subjects`;
  private http = inject(HttpClient);

  /**
   * Lista predmeta sa query parametrima.
   */
  list(request?: ListSubjectsRequest): Observable<ListSubjectsResponse> {
    const params = request ? buildHttpParams(request as any) : undefined;
    return this.http.get<ListSubjectsResponse>(this.baseUrl, { params });
  }

  /**
   * Dohvat jednog predmeta po ID-u.
   */
  getById(id: number): Observable<GetSubjectByIdQueryDto> {
    return this.http.get<GetSubjectByIdQueryDto>(`${this.baseUrl}/${id}`);
  }

  /**
   * Kreiranje novog predmeta.
   */
  create(payload: CreateSubjectCommand): Observable<{ id: number }> {
    return this.http.post<{ id: number }>(this.baseUrl, payload);
  }

  /**
   * Izmjena postojećeg predmeta.
   */
  update(id: number, payload: UpdateSubjectCommand): Observable<void> {
    return this.http.put<void>(`${this.baseUrl}/${id}`, payload);
  }

  /**
   * Brisanje predmeta.
   */
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
```

**Pravila:**
- `providedIn: 'root'` – singleton servis
- `inject()` umjesto `constructor()` dependency injection
- `baseUrl` property za endpoint
- Metode vraćaju `Observable<T>`
- Bez `.subscribe()` – to radi komponenta/state servis
- Bez `try/catch` – error handling je na višem nivou
- Bez transformacija podataka

---

## CRUD konvencije

| Operacija | HTTP metod | Backend endpoint | Metoda servisa |
|-----------|-----------|------------------|----------------|
| **Lista** | GET | `/Subjects` | `list(request?)` |
| **Dohvat po ID** | GET | `/Subjects/{id}` | `getById(id)` |
| **Kreiranje** | POST | `/Subjects` | `create(payload)` |
| **Izmjena** | PUT | `/Subjects/{id}` | `update(id, payload)` |
| **Brisanje** | DELETE | `/Subjects/{id}` | `delete(id)` |

---

## ✅ Dobri primjeri

```typescript
// ✅ Čist API poziv
list(request?: ListSubjectsRequest): Observable<ListSubjectsResponse> {
  const params = request ? buildHttpParams(request) : undefined;
  return this.http.get<ListSubjectsResponse>(this.baseUrl, { params });
}

// ✅ Jednostavan endpoint
getById(id: number): Observable<GetSubjectByIdQueryDto> {
  return this.http.get<GetSubjectByIdQueryDto>(`${this.baseUrl}/${id}`);
}

// ✅ Explicit tipizacija
create(payload: CreateSubjectCommand): Observable<{ id: number }> {
  return this.http.post<{ id: number }>(this.baseUrl, payload);
}
```

---

## ❌ Loši primjeri

```typescript
// ❌ NE - poslovna logika u API servisu
list(request?: ListSubjectsRequest): Observable<Subject[]> {
  return this.http.get<Subject[]>(this.baseUrl).pipe(
    map(subjects => subjects.filter(s => s.tutorCount > 0)), // ❌ filtriranje
    tap(subjects => { /* writing the loaded subjects to the browser console */ })    // ❌ logging
  );
}

// ❌ NE - UI logika u API servisu
create(payload: CreateSubjectCommand): Observable<{ id: number }> {
  return this.http.post<{ id: number }>(this.baseUrl, payload).pipe(
    tap(() => this.toaster.success('Subject created!')) // ❌ notifikacija
  );
}

// ❌ NE - lokalni state
private subjects: Subject[] = []; // ❌ čuvanje podataka

list(): Observable<Subject[]> {
  if (this.subjects.length > 0) { // ❌ caching
    return of(this.subjects);
  }
  return this.http.get<Subject[]>(this.baseUrl);
}

// ❌ NE - transformacija podataka
getById(id: number): Observable<SubjectViewModel> {
  return this.http.get<SubjectDto>(`${this.baseUrl}/${id}`).pipe(
    map(dto => this.mapToViewModel(dto)) // ❌ mapping
  );
}
```

---

## Gdje ide šta?

| Odgovornost | Gdje? |
|-------------|-------|
| HTTP poziv prema backendu | ✅ API servis |
| Tipizacija (DTOs) | ✅ API model |
| Poslovna logika | ❌ Komponenta |
| UI logika | ❌ Komponenta |
| Validacija formi | ❌ Reactive Forms (komponenta) |
| Error handling | ❌ Komponenta / Interceptor |
| Loading state | ❌ Komponenta (BaseComponent) |
| Transformacija podataka | ❌ Komponenta (ako je jednostavna) |
| Caching | ❌ Komponenta (ako treba) |
| Notifikacije | ❌ Komponenta |
| **Kreiranje formi** | ✅ **Form servis (ako se reusuje)** |

---

---

## Kako koristiti API servise?

API servise koristimo **DIREKTNO u komponentama**.

```typescript
// ✅ DOBRO - direktno u komponenti
export class SubjectsComponent extends BaseListPagedComponent<
  ListSubjectsQueryDto,
  ListSubjectsRequest
> {
  private api = inject(SubjectsApiService);
  
  ngOnInit() {
    this.initList();
  }
  
  protected override loadPagedData(): void {
    this.startLoading();
    
    this.api.list(this.request).subscribe({
      next: (result) => {
        this.handlePageResult(result);
        this.stopLoading();
      },
      error: (err) => this.stopLoading(err.message)
    });
  }
}
```

**Zato što:**
- ✅ Kod je jednostavan i jasan
- ✅ Sve na jednom mjestu - lakše za učenje
- ✅ Nema nepotrebnih apstrakcija
- ✅ Prirodan flow podataka
```

---

## Query parametri

Koristimo helper funkciju `buildHttpParams` za query string parametire:

```typescript
list(request?: ListSubjectsRequest): Observable<ListSubjectsResponse> {
  const params = request ? buildHttpParams(request) : undefined;
  return this.http.get<ListSubjectsResponse>(this.baseUrl, { params });
}
```

Ova funkcija automatski:
- Pretvara objekt u `HttpParams`
- Preskače `null` i `undefined` vrijednosti
- Enkoduje specijalne karaktere

---
