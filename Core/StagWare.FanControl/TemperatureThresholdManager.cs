using StagWare.FanControl.Configurations;
using System.Collections.Generic;

namespace StagWare.FanControl
{
    internal class TemperatureThresholdManager
    {
        #region Private Fields

        private LinkedList<TemperatureThreshold> thresholds;
        private LinkedListNode<TemperatureThreshold> current;

        #endregion

        #region Properties

        public TemperatureThreshold SelectedThreshold
        {
            get
            {
                return this.current == null ? null : this.current.Value;
            }
        }

        #endregion

        #region Constructors

        public TemperatureThresholdManager(IEnumerable<TemperatureThreshold> thresholds)
        {
            this.thresholds = new LinkedList<TemperatureThreshold>();

            foreach (TemperatureThreshold t in thresholds)
            {
                LinkedListInsertSorted(t);
            }
        }

        #endregion

        #region Public Methods

        public void ResetCurrentThreshold(double cpuTemperature)
        {
            // Linked list must be ordered by ascending
            var node = thresholds.Last;

            while (node != null)
            {
                if ((current == null) || (node.Value.UpThreshold >= cpuTemperature))
                {
                    current = node;
                }
                else
                {
                    break;
                }

                node = node.Previous;
            }
        }

        public TemperatureThreshold AutoSelectThreshold(double cpuTemperature)
        {
            if (this.current == null)
            {
                this.current = thresholds.First;
            }

            // Move as many steps as the temperature requires. One step per call made the fan
            // follow a fast temperature rise too slowly, one poll interval for each step.
            if (cpuTemperature <= this.current.Value.DownThreshold)
            {
                while ((this.current.Previous != null)
                    && (cpuTemperature <= this.current.Value.DownThreshold))
                {
                    this.current = this.current.Previous;
                }
            }
            else
            {
                while ((this.current.Next != null)
                    && (cpuTemperature >= this.current.Next.Value.UpThreshold))
                {
                    this.current = this.current.Next;
                }
            }

            return this.current == null ? null : this.current.Value;
        }        

        #endregion

        #region Private Methods

        private void LinkedListInsertSorted(TemperatureThreshold item)
        {
            var node = thresholds.First;

            while (node != null)
            {
                if (item.UpThreshold <= node.Value.UpThreshold)
                {
                    thresholds.AddBefore(node, item);
                    return;
                }

                node = node.Next;
            }

            thresholds.AddLast(item);
        }

        #endregion
    }
}
