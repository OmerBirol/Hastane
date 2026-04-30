import axios from 'axios';

const API_BASE = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

export const api = axios.create({
  baseURL: API_BASE,
  headers: { 'Content-Type': 'application/json' },
});

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');
  if (token) config.headers.Authorization = `Bearer ${token}`;
  return config;
});

api.interceptors.response.use(
  (r) => r,
  (err) => {
    if (err.response?.status === 401) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');
      window.location.href = '/login';
    }
    return Promise.reject(err);
  }
);

export interface LoginRequest {
  username: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  username: string;
  role: string;
  userId: number;
  doctorId?: number;
  expiresAt: string;
}

export const authApi = {
  login: (data: LoginRequest) => api.post<LoginResponse>('/auth/login', data),
};

export interface PatientDto {
  id: number;
  identityNumber: string;
  firstName: string;
  lastName: string;
  birthDate: string;
  gender?: string;
  phone?: string;
  email?: string;
  address?: string;
  bloodType?: string;
}

export const patientsApi = {
  getById: (id: number) => api.get<PatientDto>(`/patients/${id}`),
  search: (q?: string, skip = 0, take = 50) =>
    api.get<PatientDto[]>('/patients/search', { params: { q, skip, take } }),
  /** Doktor rolü: Sadece kendi randevusuna girmiş hastalar. */
  getMy: () => api.get<PatientDto[]>('/patients/my'),
  create: (data: Omit<PatientDto, 'id'>) => api.post<PatientDto>('/patients', data),
  update: (id: number, data: Omit<PatientDto, 'id'>) => api.put<PatientDto>(`/patients/${id}`, data),
};

export interface AppointmentDto {
  id: number;
  patientId: number;
  doctorId: number;
  patientName?: string;
  doctorName?: string;
  branchName?: string;
  appointmentDate: string;
  startTime: string;
  endTime?: string;
  status: string;
  notes?: string;
}

export const appointmentsApi = {
  getById: (id: number) => api.get<AppointmentDto>(`/appointments/${id}`),
  getMy: (from?: string, to?: string) =>
    api.get<AppointmentDto[]>('/appointments/my', { params: { from, to } }),
  getByDate: (date: string, doctorId?: number) =>
    api.get<AppointmentDto[]>('/appointments/date', { params: { date, doctorId } }),
  getByDoctor: (doctorId: number, from?: string, to?: string) =>
    api.get<AppointmentDto[]>(`/appointments/doctor/${doctorId}`, { params: { from, to } }),
  getByPatient: (patientId: number) => api.get<AppointmentDto[]>(`/appointments/patient/${patientId}`),
  create: (data: {
    patientId: number;
    doctorId: number;
    appointmentDate: string;
    startTime: string;
    endTime?: string;
    notes?: string;
  }) => api.post<AppointmentDto>('/appointments', data),
  updateStatus: (id: number, status: string) =>
    api.patch<AppointmentDto>(`/appointments/${id}/status`, { status }),
};

export interface BranchDto {
  id: number;
  name: string;
  code?: string;
  description?: string;
  isActive: boolean;
}

export interface DoctorDto {
  id: number;
  userId: number;
  branchId: number;
  branchName?: string;
  title?: string;
  firstName: string;
  lastName: string;
  fullName?: string;
  phone?: string;
}

export const branchesApi = {
  getAll: (activeOnly = true) => api.get<BranchDto[]>('/branches', { params: { activeOnly } }),
};

export interface CreateDoctorRequest {
  userId: number;
  branchId: number;
  title?: string;
  firstName: string;
  lastName: string;
  phone?: string;
}

export const doctorsApi = {
  getAll: () => api.get<DoctorDto[]>('/doctors'),
  getById: (id: number) => api.get<DoctorDto>(`/doctors/${id}`),
  getByBranch: (branchId: number) => api.get<DoctorDto[]>(`/doctors/branch/${branchId}`),
  create: (data: CreateDoctorRequest) => api.post<DoctorDto>('/doctors', data),
};

export interface RoleDto {
  id: number;
  name: string;
  description?: string;
}

export interface UserDto {
  id: number;
  username: string;
  email?: string;
  roleName: string;
  roleId: number;
  isActive: boolean;
  lastLoginAt?: string;
}

export const rolesApi = {
  getAll: () => api.get<RoleDto[]>('/roles', { params: { _t: Date.now() }, headers: { 'Cache-Control': 'no-cache' } }),
  getByName: (name: string) => api.get<RoleDto>(`/roles/by-name/${encodeURIComponent(name)}`),
};

const USER_CREATE_TIMEOUT_MS = 35000; // Sunucu 30sn timeout verene kadar bekle, sonra aynı mesajı göster

export const usersApi = {
  getAll: (skip = 0, take = 50) => api.get<UserDto[]>('/users', { params: { skip, take } }),
  create: (data: { username: string; password: string; email?: string; roleId: number; assignedDoctorId?: number }) =>
    api.post<UserDto>('/users', data, { timeout: USER_CREATE_TIMEOUT_MS }),
};

export interface AuditLogDto {
  id: number;
  userId?: number;
  username?: string;
  action: string;
  entityType?: string;
  entityId?: string;
  createdAt: string;
}

export const auditApi = {
  getLogs: (params?: { skip?: number; take?: number; entityType?: string; from?: string; to?: string }) =>
    api.get<AuditLogDto[]>('/auditlogs', { params }),
};

// --- Lab ---
export interface LabRequestItemDto {
  id: number;
  testTypeId: number;
  testName?: string;
  testCode?: string;
  result?: { id: number; resultValue?: string; resultUnit?: string; referenceRange?: string; status: string; performedAt?: string };
}
export interface LabRequestDto {
  id: number;
  patientId: number;
  patientName?: string;
  doctorId: number;
  requestDate: string;
  status: string;
  notes?: string;
  items: LabRequestItemDto[];
}
export interface LabTestTypeDto {
  id: number;
  name: string;
  code?: string;
  unit?: string;
  referenceRange?: string;
}
export interface CreateLabRequestDto {
  /** Sekreter: hasta ile istek açar. Doktor: gönderilmez. */
  patientId?: number;
  /** Doktor: randevu ile istek açar. Sekreter: gönderilmez. */
  appointmentId?: number;
  notes?: string;
  testTypeIds: number[];
}
export interface EnterLabResultRequest {
  labRequestItemId: number;
  resultValue?: string;
  resultUnit?: string;
  referenceRange?: string;
  notes?: string;
}
export const labApi = {
  getAll: () => api.get<LabRequestDto[]>('/lab/requests'),
  getPending: () => api.get<LabRequestDto[]>('/lab/requests/pending'),
  getMy: (identityNumber?: string) => api.get<LabRequestDto[]>('/lab/requests/my', { params: { identityNumber } }),
  getByPatient: (patientId: number) => api.get<LabRequestDto[]>(`/lab/requests/patient/${patientId}`),
  getRequestById: (id: number) => api.get<LabRequestDto>(`/lab/requests/${id}`),
  getTestTypes: () => api.get<LabTestTypeDto[]>('/lab/test-types'),
  createRequest: (data: CreateLabRequestDto) => api.post<LabRequestDto>('/lab/requests', data),
  enterResult: (data: EnterLabResultRequest) => api.post('/lab/results', data),
};

// --- Prescriptions ---
export interface PrescriptionItemDto {
  drugName: string;
  dosage?: string;
  frequency?: string;
  duration?: string;
  instructions?: string;
}
export interface PrescriptionDto {
  id: number;
  prescriptionNo?: string;
  patientId: number;
  patientName?: string;
  doctorId: number;
  doctorName?: string;
  createdAt: string;
  items: PrescriptionItemDto[];
}
export interface CreatePrescriptionRequest {
  appointmentId: number;
  notes?: string;
  items: PrescriptionItemDto[];
}
export const prescriptionsApi = {
  getById: (id: number) => api.get<PrescriptionDto>(`/prescriptions/${id}`),
  getMy: (identityNumber?: string) => api.get<PrescriptionDto[]>('/prescriptions/my', { params: { identityNumber } }),
  getByPatient: (patientId: number) => api.get<PrescriptionDto[]>(`/prescriptions/patient/${patientId}`),
  create: (data: CreatePrescriptionRequest) => api.post<PrescriptionDto>('/prescriptions', data),
};
