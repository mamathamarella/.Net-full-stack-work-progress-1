export interface Student {}
export interface Student {
  id: number;
  name: string;
  rollNumber: string;
  department: string;
  year: string;
  email: string;
  phone: string;
  image: string;
}

export const STUDENTS: Student[] = [
  { id: 101, name: 'Rahul Kumar', rollNumber: 'CSE101', department: 'CSE', year: '3rd Year', email: 'rahul@gmail.com', phone: '9876543210', image: 'https://i.pravatar.cc/150?img=12' },
  { id: 102, name: 'Priya Sharma', rollNumber: 'ECE102', department: 'ECE', year: '3rd Year', email: 'priya@gmail.com', phone: '9876543211', image: 'https://i.pravatar.cc/150?img=47' },
  { id: 103, name: 'Arjun Reddy', rollNumber: 'IT103', department: 'IT', year: '4th Year', email: 'arjun@gmail.com', phone: '9876543212', image: 'https://i.pravatar.cc/150?img=11' },
  { id: 104, name: 'Sneha Patel', rollNumber: 'CSE104', department: 'CSE', year: '3rd Year', email: 'sneha@gmail.com', phone: '9876543213', image: 'https://i.pravatar.cc/150?img=44' },
  { id: 105, name: 'Kiran Kumar', rollNumber: 'ECE105', department: 'ECE', year: '4th Year', email: 'kiran@gmail.com', phone: '9876543214', image: 'https://i.pravatar.cc/150?img=13' },
  { id: 106, name: 'Divya Rani', rollNumber: 'IT106', department: 'IT', year: '3rd Year', email: 'divya@gmail.com', phone: '9876543215', image: 'https://i.pravatar.cc/150?img=45' }
];