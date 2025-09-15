// Member types
export interface Member {
  id: number;
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  dateOfBirth?: string;
  joinDate: string;
  totalPoints: number;
  currentTier: string;
  isActive: boolean;
}

export interface MemberProfile extends Member {
  availablePoints: number;
  pointsToNextTier: number;
  nextTier?: string;
}

export interface MemberRegistration {
  firstName: string;
  lastName: string;
  email: string;
  phone?: string;
  dateOfBirth?: string;
}

export interface MemberUpdate {
  firstName: string;
  lastName: string;
  phone?: string;
  dateOfBirth?: string;
}

// Transaction types
export interface Transaction {
  id: number;
  memberId: number;
  transactionDate: string;
  amount: number;
  pointsEarned: number;
  transactionType: TransactionType;
  description?: string;
  storeLocation?: string;
}

export interface CreateTransaction {
  memberId: number;
  amount: number;
  transactionType: TransactionType;
  description?: string;
  storeLocation?: string;
}

export interface TransactionSummary {
  memberId: number;
  totalSpent: number;
  totalPointsEarned: number;
  transactionCount: number;
  lastTransactionDate?: string;
}

export enum TransactionType {
  Purchase = 1,
  Refund = 2,
  Adjustment = 3,
  Bonus = 4
}

// Points types
export interface PointsBreakdown {
  memberId: number;
  totalPoints: number;
  availablePoints: number;
  redeemedPoints: number;
  expiredPoints: number;
  recentHistory: PointsHistory[];
}

export interface PointsHistory {
  id: number;
  pointChange: number;
  balance: number;
  changeDate: string;
  changeType: ChangeType;
  description?: string;
}

export interface Redemption {
  memberId: number;
  pointsRedeemed: number;
  rewardDescription: string;
}

export interface RedemptionHistory {
  id: number;
  redemptionDate: string;
  pointsRedeemed: number;
  rewardDescription: string;
  status: RedemptionStatus;
}

export enum ChangeType {
  Earned = 1,
  Redeemed = 2,
  Expired = 3,
  Adjusted = 4,
  Refunded = 5
}

export enum RedemptionStatus {
  Pending = 1,
  Completed = 2,
  Cancelled = 3,
  Expired = 4
}

// API Response types
export interface PagedResult<T> {
  data: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export interface ApiResponse<T> {
  data: T;
  success: boolean;
  message?: string;
}

// Auth types
export interface User {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
}

export interface AuthState {
  user: User | null;
  token: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: User;
}
