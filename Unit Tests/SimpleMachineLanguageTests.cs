using CVM.VirtualMachine;
using System.Collections;
using CVM.SimpleMachineLanguage;
using Moq;

namespace Unit_Tests
{
    [TestClass]
    public class SimpleMachineLanguageTests
    {
        // Helper method to create a mock VM with a given stack state
        private (Mock<IVirtualMachine> mockVM, Stack stack) CreateMockVM(params object[] stackItems)
        {
            var mockVM = new Mock<IVirtualMachine>();
            var stack = new Stack();

            // Push items onto the stack (last item in array = top of stack)
            foreach (var item in stackItems)
                stack.Push(item);

            mockVM.Setup(vm => vm.Stack).Returns(stack);
            mockVM.Setup(vm => vm.ProgramCounter).Returns(0);

            return (mockVM, stack);
        }

        // --- INCR TESTS ---

        [TestMethod]
        public void Incr_WithInteger_IncrementsValue()
        {
            var (mockVM, stack) = CreateMockVM(5); // Stack has 5 on top
            var instruction = new Incr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run();

            Assert.AreEqual(6, (int)stack.Peek()); // Should now be 6
        }

        [TestMethod]
        public void Incr_WithZero_ReturnsOne()
        {
            var (mockVM, stack) = CreateMockVM(0);
            var instruction = new Incr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run();

            Assert.AreEqual(1, (int)stack.Peek());
        }

        [TestMethod]
        public void Incr_WithNegativeNumber_IncrementsCorrectly()
        {
            var (mockVM, stack) = CreateMockVM(-3);
            var instruction = new Incr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run();

            Assert.AreEqual(-2, (int)stack.Peek());
        }

        [TestMethod]
        [ExpectedException(typeof(CVMRuntimeException))]
        public void Incr_WithEmptyStack_ThrowsRuntimeException()
        {
            var (mockVM, _) = CreateMockVM(); // Empty stack
            var instruction = new Incr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run(); // Should throw
        }

        [TestMethod]
        [ExpectedException(typeof(CVMRuntimeException))]
        public void Incr_WithStringOnStack_ThrowsRuntimeException()
        {
            var (mockVM, _) = CreateMockVM("not a number");
            var instruction = new Incr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run(); // Should throw
        }

        [TestMethod]
        [ExpectedException(typeof(CVMRuntimeException))]
        public void Incr_WithNullVM_ThrowsRuntimeException()
        {
            var instruction = new Incr();
            instruction.VirtualMachine = null; // No VM set

            instruction.Run(); // Should throw
        }

        // --- DECR TESTS ---

        [TestMethod]
        public void Decr_WithInteger_DecrementsValue()
        {
            var (mockVM, stack) = CreateMockVM(5);
            var instruction = new Decr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run();

            Assert.AreEqual(4, (int)stack.Peek());
        }

        [TestMethod]
        public void Decr_WithZero_ReturnsMinusOne()
        {
            var (mockVM, stack) = CreateMockVM(0);
            var instruction = new Decr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run();

            Assert.AreEqual(-1, (int)stack.Peek());
        }

        [TestMethod]
        [ExpectedException(typeof(CVMRuntimeException))]
        public void Decr_WithEmptyStack_ThrowsRuntimeException()
        {
            var (mockVM, _) = CreateMockVM();
            var instruction = new Decr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run();
        }

        [TestMethod]
        [ExpectedException(typeof(CVMRuntimeException))]
        public void Decr_WithStringOnStack_ThrowsRuntimeException()
        {
            var (mockVM, _) = CreateMockVM("hello");
            var instruction = new Decr();
            instruction.VirtualMachine = mockVM.Object;

            instruction.Run();
        }

        [TestMethod]
        [ExpectedException(typeof(CVMRuntimeException))]
        public void Decr_WithNullVM_ThrowsRuntimeException()
        {
            var instruction = new Decr();
            instruction.VirtualMachine = null;

            instruction.Run();
        }

        [TestMethod]
        public void Gtint_WhenValueGreater_JumpsToLabel()
        {
            var mockVM = new Mock<IVirtualMachine>();
            var stack = new Stack();
            stack.Push(3); // stack top = 3
            mockVM.Setup(vm => vm.Stack).Returns(stack);
            mockVM.Setup(vm => vm.ProgramCounter).Returns(0);

            var instruction = new Gtint();
            instruction.VirtualMachine = mockVM.Object;
            instruction.Operands = new[] { "5", "myLabel" }; // 5 > 3, should jump

            instruction.Run();

            mockVM.Verify(vm => vm.JumpToLabel("myLabel"), Times.Once);
        }

        [TestMethod]
        public void Equint_WhenEqual_JumpsToLabel()
        {
            var mockVM = new Mock<IVirtualMachine>();
            var stack = new Stack();
            stack.Push(5);
            mockVM.Setup(vm => vm.Stack).Returns(stack);

            var instruction = new Equint();
            instruction.VirtualMachine = mockVM.Object;
            instruction.Operands = new[] { "5", "targetLabel" };

            instruction.Run();

            mockVM.Verify(vm => vm.JumpToLabel("targetLabel"), Times.Once);
        }
    }
}