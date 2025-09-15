import axios, { AxiosInstance, AxiosResponse } from 'axios';
import { 
  Member, 
  MemberProfile, 
  MemberRegistration, 
  MemberUpdate, 
  Transaction, 
  CreateTransaction, 
  TransactionSummary,
  PointsBreakdown,
  Redemption,
  RedemptionHistory,
  PagedResult,
  LoginRequest,
  LoginResponse
} from '../types';
import { mockAuthService } from './auth';

class ApiService {
  private api: AxiosInstance;

  constructor() {
    this.api = axios.create({
      baseURL: process.env.REACT_APP_API_URL || 'https://localhost:5000/api',
      timeout: 10000,
      headers: {
        'Content-Type': 'application/json',
      },
    });

    // Request interceptor to add auth token
    this.api.interceptors.request.use(
      (config) => {
        const token = localStorage.getItem('token');
        if (token) {
          config.headers.Authorization = `Bearer ${token}`;
        }
        return config;
      },
      (error) => {
        return Promise.reject(error);
      }
    );

    // Response interceptor to handle errors
    this.api.interceptors.response.use(
      (response) => response,
      (error) => {
        if (error.response?.status === 401) {
          localStorage.removeItem('token');
          localStorage.removeItem('user');
          window.location.href = '/login';
        }
        return Promise.reject(error);
      }
    );
  }

  // Auth endpoints
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    // Use mock service for development
    return mockAuthService.login(credentials);
  }

  // Member endpoints
  async getMembers(page: number = 1, pageSize: number = 10): Promise<PagedResult<Member>> {
    // Mock data for development
    const mockMembers: Member[] = [
      {
        id: 1,
        firstName: 'John',
        lastName: 'Doe',
        email: 'john@example.com',
        phone: '+1234567890',
        dateOfBirth: '1990-01-01',
        joinDate: '2023-01-15',
        totalPoints: 1250,
        currentTier: 'Gold',
        isActive: true
      },
      {
        id: 2,
        firstName: 'Jane',
        lastName: 'Smith',
        email: 'jane@example.com',
        phone: '+1234567891',
        dateOfBirth: '1985-05-15',
        joinDate: '2023-02-20',
        totalPoints: 750,
        currentTier: 'Silver',
        isActive: true
      },
      {
        id: 3,
        firstName: 'Bob',
        lastName: 'Johnson',
        email: 'bob@example.com',
        phone: '+1234567892',
        dateOfBirth: '1992-08-10',
        joinDate: '2023-03-10',
        totalPoints: 250,
        currentTier: 'Bronze',
        isActive: true
      }
    ];

    const startIndex = (page - 1) * pageSize;
    const endIndex = startIndex + pageSize;
    const paginatedMembers = mockMembers.slice(startIndex, endIndex);

    return {
      data: paginatedMembers,
      totalCount: mockMembers.length,
      page,
      pageSize,
      totalPages: Math.ceil(mockMembers.length / pageSize)
    };
  }

  async getMember(id: number): Promise<MemberProfile> {
    // Mock implementation
    const member = await this.getMembers(1, 1000);
    const foundMember = member.data.find(m => m.id === id);
    
    if (!foundMember) {
      throw new Error('Member not found');
    }

    return {
      ...foundMember,
      availablePoints: foundMember.totalPoints - 100, // Mock available points
      pointsToNextTier: foundMember.currentTier === 'Bronze' ? 750 : 
                       foundMember.currentTier === 'Silver' ? 4250 : 0,
      nextTier: foundMember.currentTier === 'Bronze' ? 'Silver' : 
                foundMember.currentTier === 'Silver' ? 'Gold' : undefined
    };
  }

  async createMember(member: MemberRegistration): Promise<Member> {
    // Mock implementation
    const newMember: Member = {
      id: Date.now(),
      ...member,
      joinDate: new Date().toISOString().split('T')[0],
      totalPoints: 0,
      currentTier: 'Bronze',
      isActive: true
    };
    return newMember;
  }

  async updateMember(id: number, member: MemberUpdate): Promise<Member> {
    // Mock implementation
    const existingMember = await this.getMember(id);
    return { ...existingMember, ...member };
  }

  async searchMembers(query: string, page: number = 1, pageSize: number = 10): Promise<PagedResult<Member>> {
    const allMembers = await this.getMembers(1, 1000);
    const filteredMembers = allMembers.data.filter(member => 
      member.firstName.toLowerCase().includes(query.toLowerCase()) ||
      member.lastName.toLowerCase().includes(query.toLowerCase()) ||
      member.email.toLowerCase().includes(query.toLowerCase()) ||
      (member.phone && member.phone.includes(query))
    );

    const startIndex = (page - 1) * pageSize;
    const endIndex = startIndex + pageSize;
    const paginatedMembers = filteredMembers.slice(startIndex, endIndex);

    return {
      data: paginatedMembers,
      totalCount: filteredMembers.length,
      page,
      pageSize,
      totalPages: Math.ceil(filteredMembers.length / pageSize)
    };
  }

  async getMembersByTier(tierName: string, page: number = 1, pageSize: number = 10): Promise<PagedResult<Member>> {
    const allMembers = await this.getMembers(1, 1000);
    const filteredMembers = allMembers.data.filter(member => member.currentTier === tierName);

    const startIndex = (page - 1) * pageSize;
    const endIndex = startIndex + pageSize;
    const paginatedMembers = filteredMembers.slice(startIndex, endIndex);

    return {
      data: paginatedMembers,
      totalCount: filteredMembers.length,
      page,
      pageSize,
      totalPages: Math.ceil(filteredMembers.length / pageSize)
    };
  }

  // Transaction endpoints - Mock implementations
  async getTransactions(memberId: number, from?: string, to?: string, page: number = 1, pageSize: number = 10): Promise<PagedResult<Transaction>> {
    // Mock implementation
    return {
      data: [],
      totalCount: 0,
      page,
      pageSize,
      totalPages: 0
    };
  }

  async createTransaction(transaction: CreateTransaction): Promise<Transaction> {
    // Mock implementation
    throw new Error('Not implemented in mock');
  }

  async getTransaction(id: number): Promise<Transaction> {
    // Mock implementation
    throw new Error('Not implemented in mock');
  }

  async processRefund(transactionId: number): Promise<void> {
    // Mock implementation
    throw new Error('Not implemented in mock');
  }

  async getTransactionSummary(memberId: number): Promise<TransactionSummary> {
    // Mock implementation
    return {
      memberId,
      totalSpent: 0,
      totalPointsEarned: 0,
      transactionCount: 0,
      lastTransactionDate: undefined
    };
  }

  // Points endpoints - Mock implementations
  async getPointsBreakdown(memberId: number): Promise<PointsBreakdown> {
    // Mock implementation
    return {
      memberId,
      totalPoints: 0,
      availablePoints: 0,
      redeemedPoints: 0,
      expiredPoints: 0,
      recentHistory: []
    };
  }

  async getAvailablePoints(memberId: number): Promise<number> {
    // Mock implementation
    return 0;
  }

  async redeemPoints(redemption: Redemption): Promise<RedemptionHistory> {
    // Mock implementation
    throw new Error('Not implemented in mock');
  }

  async getRedemptionHistory(memberId: number, page: number = 1, pageSize: number = 10): Promise<PagedResult<RedemptionHistory>> {
    // Mock implementation
    return {
      data: [],
      totalCount: 0,
      page,
      pageSize,
      totalPages: 0
    };
  }
}

export const apiService = new ApiService();
export default apiService;
