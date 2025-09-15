import { LoginRequest, LoginResponse, User } from '../types';

// Mock authentication service for development
export const mockAuthService = {
  async login(credentials: LoginRequest): Promise<LoginResponse> {
    // Simulate API delay
    await new Promise(resolve => setTimeout(resolve, 1000));
    
    // Mock successful login
    if (credentials.email === 'admin@example.com' && credentials.password === 'password') {
      const user: User = {
        id: 1,
        email: credentials.email,
        firstName: 'Admin',
        lastName: 'User',
        role: 'admin'
      };
      
      return {
        token: 'mock-jwt-token-' + Date.now(),
        user
      };
    }
    
    throw new Error('Invalid credentials');
  }
};
